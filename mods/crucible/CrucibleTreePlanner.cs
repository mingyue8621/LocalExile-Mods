using GameServer.Core;
using GameServer.Core.Protocol.Instance;

namespace GameServer.Modules.Crucible;

/// <summary>
/// Grows the bare <c>row 0</c> chain that the item editor and Path of Building imports write (neither can express a
/// branch) into the shape a Crucible weapon carries: 1 / 2 / 3 / (3 or 4) / 1 nodes per column, every modifier of the
/// chain on a column its <c>WeaponPassiveSkills.NodeSpawnLocation</c> allows, and the remaining slots rolled exactly
/// as <see cref="CrucibleTreeEngine.GenerateTree"/> rolls them.
/// <para>Runs on every read of such an item, so the tree is a fresh roll each time; the reader caches the result on
/// the item instance for the rest of the login. A chain that cannot be placed is returned unchanged rather than as a
/// tree the client would refuse.</para>
/// </summary>
public static class CrucibleTreePlanner
{
    /// <summary>Nodes in a completed column: the shape the player expects, the fourth one a coin toss (poewiki).</summary>
    static int NodesInColumn(int column, Random random) => column switch
    {
        0 => 1,
        1 => 2,
        2 => 3,
        3 => random.Next(2) == 0 ? 3 : 4,
        _ => 1,
    };

    /// <summary>Whether <paramref name="tree"/> is exactly the bare chain — one node per column in row 0, no links
    /// named in its masks. That is the only shape completed; every other tree is taken as written.</summary>
    public static bool IsBareChain(WeaponPassiveTreeState tree)
    {
        if (!tree.HasTree || tree.Nodes.Count is < 1 or > WeaponPassiveTreeState.ColumnCount) return false;
        if (tree.LeftParentConnections != 0 || tree.RightParentConnections != 0) return false;
        if (tree.Layout != tree.Allocation) return false;
        ushort chain = 0;
        for (int col = 0; col < tree.Nodes.Count; col++)
            chain |= (ushort)(1 << CrucibleTreeTopology.BitIndex(col, 0));
        return tree.Layout == chain;
    }

    /// <summary>Completes a bare chain, or returns it unchanged when a modifier cannot be placed on a column its row
    /// allows or the planned shape would not survive the clean-up (<see cref="CrucibleTreeTopology.Normalize"/>).</summary>
    public static WeaponPassiveTreeState Complete(
        Item item,
        WeaponPassiveTreeState chain,
        CrucibleTables tables,
        ItemCatalog items,
        ModCatalog mods,
        Random random,
        bool hardMode = false)
    {
        if (!IsBareChain(chain)) return chain;
        if (items.ByHash(item.TypeHash) is not { } type) return chain;
        if (!ClientTables.Has("WeaponPassiveSkills")) return chain;

        int ilvl = Math.Clamp(item.ItemLevel == 0 ? (int)Math.Max(1, chain.BalanceItemLevel) : item.ItemLevel, 1, 100);
        var tags = CrucibleTreeEngine.RollTagsFor(item, type, mods);
        var usedSkillIds = new HashSet<string>(StringComparer.Ordinal);
        var usedFamilies = new HashSet<int>();

        // 1. Each chain modifier keeps a layer of its own: the smallest column its row allows beyond the previous
        //    one, or the shallowest it allows when the chain runs deeper than that row can go.
        var chainColumn = new int[chain.Nodes.Count];
        var chainNodes = new List<WeaponPassiveTreeNode>[CrucibleTreeTopology.Columns];
        for (int col = 0; col < chainNodes.Length; col++) chainNodes[col] = [];

        int previous = -1;
        for (int i = 0; i < chain.Nodes.Count; i++)
        {
            var allowed = AllowedColumns(tables, mods, chain.Nodes[i].ModHash);
            if (allowed.Count == 0) return chain;
            chainColumn[i] = Math.Clamp(allowed.FirstOrDefault(column => column > previous, allowed[0]),
                0, CrucibleTreeTopology.Columns - 1);
            previous = chainColumn[i];
            chainNodes[chainColumn[i]].Add(chain.Nodes[i]);

            if (mods.ByHash(chain.Nodes[i].ModHash) is not { } mod) continue;
            usedFamilies.UnionWith(mod.Families);
            if (tables.SkillByModRow.TryGetValue(mod.Row, out var skill)) usedSkillIds.Add(skill.Id);
        }

        // 2. The rows of each column, root first so the run of allocated nodes the chain walks stays joined, and every
        //    row able to reach a node of the column before it (an edge row has its only parent, 0x1424bd5a0).
        var rowsInColumn = new int[CrucibleTreeTopology.Columns];
        var nodesByBit = new WeaponPassiveTreeNode?[CrucibleTreeTopology.MaxSlots];
        ushort layout = 0;

        for (int col = 0; col < CrucibleTreeTopology.Columns; col++)
        {
            int count = Math.Max(NodesInColumn(col, random), chainNodes[col].Count);
            if (count > col + 1) return chain;

            var candidates = new List<int>(col + 1);
            for (int row = 0; row <= col; row++)
            {
                if (col == 0) { candidates.Add(row); continue; }
                int before = rowsInColumn[col - 1];
                bool left = row > 0 && (before & (1 << (row - 1))) != 0;
                bool right = row < col && (before & (1 << row)) != 0;
                if (row == 0 ? right : row == col ? left : left || right) candidates.Add(row);
            }
            if (candidates.Count < count) return chain;

            var rest = candidates.Where(row => row != 0).ToList();
            for (int i = rest.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (rest[i], rest[j]) = (rest[j], rest[i]);
            }
            var picked = new List<int>(count) { 0 };
            picked.AddRange(rest.Take(count - 1));
            picked.Sort();

            int mask = 0;
            foreach (int row in picked) mask |= 1 << row;
            rowsInColumn[col] = mask;

            // 3. The chain's modifiers take the shallow rows of their column, every other slot is rolled for the layer.
            int next = 0;
            foreach (int row in picked)
            {
                int bit = CrucibleTreeTopology.BitIndex(col, row);
                layout |= (ushort)(1 << bit);
                if (next < chainNodes[col].Count) { nodesByBit[bit] = chainNodes[col][next++]; continue; }
                if (CrucibleTreeEngine.RollNodeForColumn(tables, mods, tags, ilvl, col + 1, usedFamilies, usedSkillIds,
                        hardMode, random) is not { } rolled) return chain;
                nodesByBit[bit] = rolled;
            }
        }

        // 4. The planned slots must survive the clean-up a generated tree goes through; otherwise nothing is changed.
        var clean = CrucibleTreeTopology.Normalize(layout, 0, 0);
        if (clean.Layout != layout) return chain;

        var bits = CrucibleTreeTopology.BitsInOrder(clean.Layout);
        var nodes = new List<WeaponPassiveTreeNode>(bits.Count);
        foreach (int bit in bits)
        {
            if (nodesByBit[bit] is not { } node) return chain;
            nodes.Add(node);
        }

        // 5. Experience to the bar that unlocks the last column, so any node can be taken. The points are handed out on
        //    the column the chain ends in and the ones before it; the rest of the tree is the player's to pick.
        uint balanceLevel = Math.Clamp(chain.BalanceItemLevel == 0 ? (uint)ilvl : chain.BalanceItemLevel, 1u, 100u);
        var balance = tables.BalanceFor((int)balanceLevel);

        int lastChainColumn = 0;
        foreach (int column in chainColumn) lastChainColumn = Math.Max(lastChainColumn, column);
        ushort allocation = 0;
        for (int col = 0; col <= lastChainColumn; col++)
            allocation |= (ushort)(1 << CrucibleTreeTopology.BitIndex(col, 0));

        return new WeaponPassiveTreeState(
            BalanceItemLevel: balanceLevel,
            Experience: (uint)Math.Max(0, balance.Bar(CrucibleTreeTopology.Columns)),
            HasTree: true,
            Layout: clean.Layout,
            Allocation: (ushort)(allocation & clean.Layout),
            LeftParentConnections: clean.LeftParents,
            RightParentConnections: clean.RightParents,
            PendingCol0: -1, PendingCol1: -1, PendingCol2: -1, PendingCol3: -1, PendingCol4: -1,
            Nodes: nodes);
    }

    /// <summary>The 0-based columns the <c>NodeSpawnLocation</c> of the row's <c>WeaponPassiveSkills</c> entry allows,
    /// ascending; empty when the mod has no such row (nothing known about where it may sit).</summary>
    static List<int> AllowedColumns(CrucibleTables tables, ModCatalog mods, ushort modHash)
    {
        var columns = new List<int>(CrucibleTreeTopology.Columns);
        if (mods.ByHash(modHash) is not { } mod || !tables.SkillByModRow.TryGetValue(mod.Row, out var skill))
            return columns;
        foreach (int spawn in skill.SpawnColumns)
        {
            if (spawn < 1 || spawn > CrucibleTreeTopology.Columns) continue;
            if (!columns.Contains(spawn - 1)) columns.Add(spawn - 1);
        }
        columns.Sort();
        return columns;
    }
}

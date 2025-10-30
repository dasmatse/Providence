using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public List<CardNode> nodes = new List<CardNode>();
    public List<CardNode> entryNodes = new List<CardNode>(); // nodes where dice begin
    public SuspectSO currentSuspect;
    public int maxStepsPerDie = 20;

    // register/unregister nodes (call on create/destroy)
    public void RegisterNode(CardNode node) { if(!nodes.Contains(node)) nodes.Add(node); }
    public void UnregisterNode(CardNode node) { nodes.Remove(node); }

    public void AddEntryNode(CardNode node) { if(!entryNodes.Contains(node)) entryNodes.Add(node); }

    // public API: start processing a set of dice
    public void ProcessDiceBatch(List<DiceModel> dice)
    {
        foreach (var d in dice)
        {
            // choose start node: either first entryNodes (can be multiple). For now, run across all entry nodes:
            foreach (var entry in entryNodes)
            {
                ProcessSingleDieThroughGraph(d, entry);
            }
        }
    }

    private void ProcessSingleDieThroughGraph(DiceModel die, CardNode start)
    {
        // We simulate moving single die along nodes; we select next node by link weights; protect loops
        CardNode current = start;
        int steps = 0;
        HashSet<CardNode> visited = new HashSet<CardNode>();

        while (current != null && steps < maxStepsPerDie)
        {
            current.ApplyEffects(die, currentSuspect); // apply effects from this node
            visited.Add(current);
            // choose next
            var nexts = current.nextNodes;
            if (nexts == null || nexts.Count == 0) break;

            // if only one next — go there
            if (nexts.Count == 1) current = nexts[0];
            else
            {
                // weighted random selection (equal weights by default)
                current = ChooseNextNode(nexts);
            }

            // avoid infinite loops: if already visited and no new nodes, break or allow single loop only once
            steps++;
            if (visited.Contains(current) && steps >= maxStepsPerDie) break;
        }
    }

    private CardNode ChooseNextNode(List<CardNode> nexts)
    {
        // simple uniform choice for now
        int idx = Random.Range(0, nexts.Count);
        return nexts[idx];
    }
}

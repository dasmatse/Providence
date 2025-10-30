using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-50)]
public class LinkManager : MonoBehaviour
{
    public static LinkManager Instance { get; private set; }

    [Header("Визуал стрелки")]
    public LinkLine linkLinePrefab; // назначь префаб в инспекторе

    private readonly List<CardLink> links = new List<CardLink>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public bool AddLink(DraggableCard from, DraggableCard to)
    {
        if (!from || !to || from == to) return false;
        if (links.Exists(l => l.from == from && l.to == to)) return false;

        var link = new CardLink { from = from, to = to };
        links.Add(link);

        // визуальная линия
        if (linkLinePrefab)
        {
            var line = Instantiate(linkLinePrefab, transform);
            line.Bind(from, to);
            link.runtimeLine = line;
        }

        return true;
    }

    public void RemoveLinksOf(DraggableCard card)
    {
        for (int i = links.Count - 1; i >= 0; i--)
        {
            if (links[i].from == card || links[i].to == card)
            {
                if (links[i].runtimeLine) Destroy(links[i].runtimeLine.gameObject);
                links.RemoveAt(i);
            }
        }
    }

    public List<DraggableCard> GetNext(DraggableCard from)
    {
        var result = new List<DraggableCard>();
        foreach (var l in links) if (l.from == from && l.to) result.Add(l.to);
        return result;
    }

    public bool HasIncoming(DraggableCard node)
    {
        foreach (var l in links) if (l.to == node) return true;
        return false;
    }

    public List<DraggableCard> GetEntryCards(Transform boardRoot)
    {
        var entries = new List<DraggableCard>();
        foreach (Transform child in boardRoot)
        {
            var c = child.GetComponent<DraggableCard>();
            if (c && !HasIncoming(c)) entries.Add(c);
        }
        return entries;
    }

    private class CardLink
    {
        public DraggableCard from;
        public DraggableCard to;
        public LinkLine runtimeLine;
    }
}

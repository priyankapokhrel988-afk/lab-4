using System;
using System.Collections.Generic;

/// <summary>
/// Highest points first. Players with the same points are sorted by name, A to Z.
/// This one is complete: use it as your pattern for Task 2.
/// </summary>
public class PointsComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = b.Points.CompareTo(a.Points);   // b before a = highest first
        if (result != 0)
            return result;
        return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
    }
}




// Platinum first, then Gold, Silver, Bronze.
// Same tier: highest points first, then name A to Z.
public class TierComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = Array.IndexOf(Player.TierOrder, a.Tier)
            .CompareTo(Array.IndexOf(Player.TierOrder, b.Tier));

        if (result != 0)
            return result;

        result = b.Points.CompareTo(a.Points);

        if (result != 0)
            return result;

        return string.Compare(a.Name, b.Name,
            StringComparison.OrdinalIgnoreCase);
    }
}

// Most recent LastMatch first. Same date: name A to Z.
public class DateComparer : IComparer<Player>
{
    public int Compare(Player a, Player b)
    {
        int result = b.LastMatch.CompareTo(a.LastMatch);

        if (result != 0)
            return result;

        return string.Compare(a.Name, b.Name,
            StringComparison.OrdinalIgnoreCase);
    }
    class WinsComparer : IComparer<Player>
    {
        public int Compare(Player x, Player y)
        {
            // Highest wins first
            int result = y.Wins.CompareTo(x.Wins);

            // If wins are equal, compare points (highest first)
            if (result == 0)
                result = y.Points.CompareTo(x.Points);

            // If points are also equal, sort by name
            if (result == 0)
                result = string.Compare(
                    x.Name, y.Name,
                    StringComparison.OrdinalIgnoreCase);

            return result;
        }
    }
}



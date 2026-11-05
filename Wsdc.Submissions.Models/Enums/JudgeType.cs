namespace Wsdc.Submissions.Models.Enums;

/// <summary>
/// Judging role of a scoring entry
/// </summary>
public enum JudgeType
{
    /// <summary>
    /// Reserved default value. Not valid for submitted scoring entries.
    /// </summary>
    Undefined = 0,

    /// <summary>
    /// General judging panel member.
    /// </summary>
    Judge = 1,

    /// <summary>
    /// Chief judge (or secondary chief judge acting as chief judge for the contest).
    /// </summary>
    ChiefJudge = 2,

    /// <summary>
    /// Raw score judge scoring a single role outside the judging panel.
    /// </summary>
    RawScoreJudge = 3
}

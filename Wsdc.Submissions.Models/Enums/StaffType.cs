namespace Wsdc.Submissions.Models.Enums;

/// <summary>
/// Type of staff member at an event
/// </summary>
public enum StaffType
{
    /// <summary>
    /// Reserved default value. Not valid for submitted staff.
    /// </summary>
    Undefined = 0,

    /// <summary>
    /// Event director staff member.
    /// </summary>
    Director = 1,

    /// <summary>
    /// Primary chief judge staff member.
    /// </summary>
    ChiefJudge = 2,

    /// <summary>
    /// Secondary chief judge staff member.
    /// </summary>
    ChiefJudgeSecondary = 3,

    /// <summary>
    /// Raw score judge staff member.
    /// </summary>
    RawScoreJudge = 4,

    /// <summary>
    /// Scorer staff member.
    /// </summary>
    Scorer = 5
}


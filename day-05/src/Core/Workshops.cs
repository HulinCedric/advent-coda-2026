using System.Diagnostics.CodeAnalysis;

namespace Day05.Core;

[SuppressMessage("ReSharper", "InconsistentNaming", Justification = "A port is named in domain language")]
public interface Workshops
{
    Task<IReadOnlyList<Workshop>> TopElvesOfEachWorkshop();
}
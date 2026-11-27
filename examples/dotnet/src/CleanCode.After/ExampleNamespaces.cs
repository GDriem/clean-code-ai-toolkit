using System.Diagnostics.CodeAnalysis;

// The talk uses one folder (and namespace) per example, e.g. "Ex16_UnionTypes", so slides, docs and
// code line up. CA1707 is suppressed ONLY for these namespace names, not globally: every other
// identifier in the After project must still follow the .NET naming guidelines.
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex11_BoyScoutRule")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex12_CodeSmells")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex13_Refactoring")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex14_Overengineering")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex15_ErrorHandling")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex16_UnionTypes")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex17_PatternMatching")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex18_ModernPerformance")]
[assembly: SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Example-per-folder naming convention of the talk.", Scope = "namespace", Target = "~N:CleanCode.After.Ex19_AiCodeReview")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex01_MeaningfulNames")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex02_Dry")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex03_Kiss")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex04_Yagni")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex05_Srp")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex06_Ocp")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex07_Lsp")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex08_Isp")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex09_Dip")]
[assembly: SuppressMessage("Naming", "CA1707", Justification = "Numbered example namespaces", Scope = "namespace", Target = "~N:CleanCode.After.Ex10_SmallFunctions")]

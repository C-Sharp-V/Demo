# Demo solution

## Project files

The demo projects don't use code analysis and don't turn warnings into errors. This overrides the project settings of the global instructions for this solution:
+ Do not set `TreatWarningsAsErrors`, `EnableNETAnalyzers`, `AnalysisLevel`, `CodeAnalysisTreatWarningsAsErrors` or `EnforceCodeStyleInBuild`.
+ Do not reference analyzer packages such as StyleCop, Nullable.Extended, IDisposableAnalyzers or CSharpLatest.
+ A project sets `Nullable` to `enable`, `Platforms` to `x64`, `GenerateDocumentationFile`, and the `Debug`, `Release` and `Verification` configurations, as the `Calendar` project does.

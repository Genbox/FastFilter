#!/usr/bin/env dotnet
// The Builder actions of this repository. Run "dotnet Build.cs -- --help" for the actions and options.
// global.json pins Genbox.Sdk.Build, the SDK that references Builder.
#:sdk Genbox.Sdk.Build

return BuilderHost.Run(args,
[
    new Solution("FastFilter.slnx", Package.Library("Genbox.FastFilter")),
    new Test("FastFilter.Tests"),
    new Benchmark("FastFilter.Benchmarks")
]);
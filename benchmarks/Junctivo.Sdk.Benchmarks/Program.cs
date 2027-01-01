using BenchmarkDotNet.Running;

BenchmarkSwitcher.FromAssembly(typeof(Junctivo.Sdk.Benchmarks.ExchangeRedactorBenchmarks).Assembly).Run(args);

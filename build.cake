#tool nuget:?package=NUnit.ConsoleRunner&version=4.0.0-beta.5

// Load the recipe 
#load nuget:?package=NUnit.Cake.Recipe&version=2.0.0-beta.6
// Comment out above line and uncomment below for local tests of recipe changes
//#load ../NUnit.Cake.Recipe/recipe/*.cake

static readonly ExtensionSpecifier[] AGENTS = [
    new("NUnit.Extension.Net462PluggableAgent", "nunit-extension-net462-pluggable-agent", "4.1.2"),
    new("NUnit.Extension.Net80PluggableAgent", "nunit-extension-net80-pluggable-agent", "4.1.3"),
    new("NUnit.Extension.Net90PluggableAgent", "nunit-extension-net90-pluggable-agent", "4.1.2") ];

// The standard console runs every package test. The .NET console (NUnit4DotNetRunner)
// is left out until nunit/NUnit.Cake.Recipe#142 is fixed.
static readonly IPackageTestRunner[] StandardRunners = [
    new NUnitConsoleRunner("NUnit.ConsoleRunner", "4.0.0-beta.5") { Dependencies = AGENTS } ];

// Initialize BuildSettings
BuildSettings.Initialize(
    Context,
    "NUnit Project Loader",
    "nunit-project-loader",
    solutionFile: "nunit-project-loader.sln",
	unitTestRunner: new NUnitLiteRunner(),
	unitTests: "**/*.Tests.exe");

//////////////////////////////////////////////////////////////////////
// PACKAGE TESTS
//////////////////////////////////////////////////////////////////////

var SingleAssembly_AllTestsPass = new PackageTest (1, "SingleAssembly_AllTestsPass")
{
	Description = "Project with one assembly, all tests pass",
	Arguments = "../../PassingAssembly.nunit",
	ExpectedResult = new ExpectedResult("Passed") {
		Total = 4, Passed = 4, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
		Assemblies = new[] { new ExpectedAssemblyResult("test-lib-1.dll", ".NETFramework,Version=v4.6.2") } }
};

var SingleAssembly_SomeTestsFail = new PackageTest (1, "SingleAssembly_SomeTestsFail")
{
    Description = "Project with one assembly, some failures",
    Arguments = "../../FailingAssembly.nunit",
    ExpectedResult = new ExpectedResult("Failed") {
		Total = 9, Passed = 4, Failed = 2, Warnings = 0, Inconclusive = 1, Skipped = 2,
		Assemblies = new[] { new ExpectedAssemblyResult("test-lib-2.dll", ".NETFramework,Version=v4.6.2") } }
};

var BothAssembliesTogether = new PackageTest (1, "BothAssembliesTogether")
{
    Description = "Project with both assemblies",
    Arguments = "../../BothAssemblies.nunit",
    ExpectedResult = new ExpectedResult("Failed") {
		Total = 13, Passed = 8, Failed = 2, Warnings = 0, Inconclusive = 1, Skipped = 2,
		Assemblies = new[] {
			new ExpectedAssemblyResult("test-lib-1.dll", ".NETFramework,Version=v4.6.2"),
			new ExpectedAssemblyResult("test-lib-2.dll", ".NETFramework,Version=v4.6.2") } }
};

var SingleNetCoreAssembly_AllTestsPass = new PackageTest (1, "SingleNetCoreAssembly_AllTestsPass")
{
    Description = "Project with one .NET Core assembly, all tests pass",
    Arguments = "../../PassingAssemblyNetCore.nunit",
    ExpectedResult = new ExpectedResult("Passed") {
		Total = 4, Passed = 4, Failed = 0, Warnings = 0, Inconclusive = 0, Skipped = 0,
		Assemblies = new[] { new ExpectedAssemblyResult("test-lib-1.dll", ".NETCoreApp,Version=v6.0") } }
};

var SingleNetCoreAssembly_SomeTestsFail = new PackageTest (1, "SingleNetCoreAssembly_SomeTestsFail")
{
    Description = "Project with one .NET Core assembly, some failures",
    Arguments = "../../FailingAssemblyNetCore.nunit",
    ExpectedResult = new ExpectedResult("Failed") {
		Total = 9, Passed = 4, Failed = 2, Warnings = 0, Inconclusive = 1, Skipped = 2,
		Assemblies = new[] { new ExpectedAssemblyResult("test-lib-2.dll", ".NETCoreApp,Version=v6.0") } }
};

var BothNetCoreAssembliesTogether = new PackageTest (1, "BothNetCoreAssembliesTogether")
{
    Description = "Project with both .NET Core assemblies",
    Arguments = "../../BothAssembliesNetCore.nunit",
    ExpectedResult = new ExpectedResult("Failed") {
		Total = 13, Passed = 8, Failed = 2, Warnings = 0, Inconclusive = 1, Skipped = 2,
		Assemblies = new[] {
			new ExpectedAssemblyResult("test-lib-1.dll", ".NETCoreApp,Version=v6.0"),
			new ExpectedAssemblyResult("test-lib-2.dll", ".NETCoreApp,Version=v6.0") } }
};

var ListExtensions = new PackageTest(1, "ListExtensions")
{
    Description = "List all extensions in case of failure",
    Arguments = "--list-extensions"
};

var AllTests = new PackageTest[] {
	SingleAssembly_AllTestsPass,
	SingleAssembly_SomeTestsFail,
	BothAssembliesTogether,
	SingleNetCoreAssembly_AllTestsPass,
	SingleNetCoreAssembly_SomeTestsFail,
	BothNetCoreAssembliesTogether,
	ListExtensions
};

//////////////////////////////////////////////////////////////////////
// NUGET PACKAGE
//////////////////////////////////////////////////////////////////////

BuildSettings.Packages.Add(
	new NuGetPackage(
		"NUnit.Extension.NUnitProjectLoader",
		source: "nuget/nunit-project-loader.nuspec",
		checks: new PackageCheck[] {
			HasFiles("LICENSE.txt", "nunit_256.png"),
			HasDirectory("tools").WithFile("nunit-project-loader.legacy.addins"),
			HasDirectory("tools/net462").WithFiles("nunit-project-loader.dll", "nunit.engine.api.dll"),
			HasDirectory("tools/net8.0").WithFiles("nunit-project-loader.dll", "nunit.engine.api.dll") },
		tests: AllTests,
		testRunners: StandardRunners
	));

//////////////////////////////////////////////////////////////////////
// CHOCOLATEY PACKAGE
//////////////////////////////////////////////////////////////////////

BuildSettings.Packages.Add(
	new ChocolateyPackage(
		"nunit-extension-nunit-project-loader",
		source: "choco/nunit-project-loader.nuspec",
		checks: new PackageCheck[] {
			HasDirectory("tools").WithFiles("LICENSE.txt", "VERIFICATION.txt", "nunit-project-loader.legacy.addins"),
			HasDirectory("tools/net462").WithFiles("nunit-project-loader.dll", "nunit.engine.api.dll"),
			HasDirectory("tools/net8.0").WithFiles("nunit-project-loader.dll", "nunit.engine.api.dll") },
		tests: AllTests,
		testRunners: StandardRunners
	));

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

Build.Run();

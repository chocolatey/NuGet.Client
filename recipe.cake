#load nuget:?package=Chocolatey.Cake.Recipe&version=0.32.1

///////////////////////////////////////////////////////////////////////////////
// ADDINS
///////////////////////////////////////////////////////////////////////////////

// (None)

///////////////////////////////////////////////////////////////////////////////
// RECIPE SETUP
///////////////////////////////////////////////////////////////////////////////

Environment.SetVariableNames();

// MSBuild reads environment variables as properties. This one selects the set
// of projects and frameworks that Chocolatey uses, as build.legacy.ps1 -ChocolateyBuild
// does.
System.Environment.SetEnvironmentVariable("ChocolateyBuild", "true");

Func<FilePathCollection> getProjectsToPack = () => GetFiles(BuildParameters.SourceDirectoryPath + "/NuGet.Core/**/*.csproj");

BuildParameters.SetParameters(
    context: Context,
    buildSystem: BuildSystem,
    sourceDirectoryPath: "./src",
    solutionFilePath: "./NuGet.sln",
    title: "NuGet.Client",
    repositoryOwner: "chocolatey",
    repositoryName: "NuGet.Client",
    productName: "Chocolatey NuGet Client Libraries",
    productDescription: "Chocolatey NuGet client library.",
    productCopyright: string.Format("Copyright © 2023 - {0} Chocolatey Software, Inc. Copyright © Microsoft Corporation. All rights reserved.", DateTime.Now.Year),
    testDirectoryPath: "./test",
    // Not every test project ends in ".Tests", so match them by folder.
    unitTestAssemblyProjectPattern: "/NuGet.Core.Tests/**/*.csproj",
    integrationTestAssemblyProjectPattern: "/NuGet.Core.FuncTests/**/*.csproj",
    shouldRunDotNetPack: true,
    getProjectsToPack: getProjectsToPack,
    // The projects sign themselves with chocolatey.snk, see build/sign.targets.
    shouldStrongNameOutputAssemblies: false,
    shouldStrongNameSignDependentAssemblies: false,
    shouldObfuscateOutputAssemblies: false,
    shouldAuthenticodeSignOutputAssemblies: false,
    shouldAuthenticodeSignPowerShellScripts: false,
    shouldVerifyPowerShellScripts: false,
    shouldRunPSScriptAnalyzer: false,
    shouldRunDotNetFormat: false,
    shouldRunInspectCode: false,
    shouldRunChocolatey: false,
    shouldRunDocker: false,
    shouldRunTransifex: false,
    shouldGenerateSolutionVersionCSharpFile: false,
    // Publishing stays off until the packages from this build have been checked.
    shouldPublishPreReleasePackages: false,
    shouldPublishReleasePackages: false);

BuildParameters.PrintParameters(Context);

// The default filter is built from the title, which does not match the assembly names
ToolSettings.SetToolSettings(context: Context,
    testCoverageFilter: "+[Chocolatey.NuGet*]* -[*.Tests]*");

///////////////////////////////////////////////////////////////////////////////
// PROJECT SPECIFIC TASKS
///////////////////////////////////////////////////////////////////////////////

// (None)

///////////////////////////////////////////////////////////////////////////////
// RUN IT!
///////////////////////////////////////////////////////////////////////////////

Build.RunDotNet();

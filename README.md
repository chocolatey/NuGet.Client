# NuGet Client Libraries for Chocolatey

Chocolatey Software maintains these libraries for use in its products.
They started as a fork of [NuGet.Client](https://github.com/NuGet/NuGet.Client),
and are now a separate product that takes upstream changes.

## Building

The build uses source from two submodules, so fetch them once after cloning:

```powershell
git submodule update --init
```

Then build from the root of the repository:

```powershell
.\build.bat
```

## Public APIs

Changes to public APIs are recorded in the `PublicAPI.Unshipped.txt` files.
When releasing, move them into the `PublicAPI.Shipped.txt` files:

```powershell
dotnet run --project tools-local\ship-public-apis\ship-public-apis.csproj
```

## License

See [LICENSE.txt](LICENSE.txt).

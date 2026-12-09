# nunit-project-loader

### Latest Production Release

![](https://img.shields.io/nuget/v/NUnit.Extension.NUnitProjectLoader.svg)
![](https://img.shields.io/nuget/dt/NUnit.Extension.NUnitProjectLoader.svg)

![](https://img.shields.io/chocolatey/v/nunit-extension-nunit-project-loader.svg)
![](https://img.shields.io/chocolatey/dt/nunit-extension-nunit-project-loader.svg)

### Latest Dev Builds

![](https://img.shields.io/badge/nuget-3.18.0--dev00037-blue)

![](https://img.shields.io/myget/nunit/vpre/NUnit.Extension.NUnitProjectLoader.svg?label="nuget")
![](https://img.shields.io/rprouse.myget/nunit/dt/NUnit.Extension.NUnitProjectLoader.svg)

![](https://img.shields.io/myget/nunit/vpre/nunit-extension-nunit-project-loader.svg?label=chccolatey)
![](https://img.shields.io/rprouse.myget/nunit/dt/nunit-extension-nunit-project-loader.svg)


NUnit engine extension that enables loading of nunit projects

## Building

```
build -t Test
build -t Package
```

`build` wraps the [NUnit.Cake.Recipe](https://github.com/nunit/NUnit.Cake.Recipe) Cake script.
The GitHub Actions workflows follow the standard templates kept with the recipe, in
[NUnit.Cake.Recipe/templates/github-actions](https://github.com/nunit/NUnit.Cake.Recipe/tree/main/templates/github-actions).

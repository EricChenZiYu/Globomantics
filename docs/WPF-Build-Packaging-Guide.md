# WPF Build & Packaging Guide - Globomantics Project

This document consolidates key learnings from setting up automated Release builds, NuGet packaging, and WPF best practices for the Globomantics.UI.WPF library.

---

## Table of Contents
1. [Project Build Configuration](#project-build-configuration)
2. [NuGet Packaging Best Practices](#nuget-packaging-best-practices)
3. [MSBuild Property Reference](#msbuild-property-reference)
4. [XML Namespaces in XAML](#xml-namespaces-in-xaml)
5. [Triggers vs VisualStateManager](#triggers-vs-visualstatemanager)
6. [Troubleshooting Common Issues](#troubleshooting-common-issues)

---

## Project Build Configuration

### Release Build Setup

The `Globomantics.UI.WPF.csproj` is configured to:
- Build a WPF library (`.dll`) targeting .NET 8 Windows
- Automatically create a NuGet package on Release builds
- Copy the package to a configurable drop location

**Key Command:**
```powershell
dotnet build Globomantics.sln -c Release
```

**What Happens:**
1. Compiles `.cs` files → `Globomantics.UI.WPF.dll`
2. Compiles `.xaml` files → `.baml` (binary XAML)
3. Generates `Globomantics.UI.WPF.1.0.0.nupkg` (auto-pack enabled)
4. Copies `.nupkg` to `artifacts\nuget\` (or custom path)

---

## NuGet Packaging Best Practices

### Essential Properties for Release

```xml
<PropertyGroup Condition="'$(Configuration)' == 'Release'">
    <GeneratePackageOnBuild>true</GeneratePackageOnBuild>
    <PackageOutputPath>$(OutputPath)</PackageOutputPath>
    <PackageId>Globomantics.UI.WPF</PackageId>
    <Authors>Globomantics</Authors>
    <RepositoryUrl>https://github.com/Globomantics/Globomantics.UI.WPF</RepositoryUrl>
    <PackageReadmeFile>README.nuget.md</PackageReadmeFile>
</PropertyGroup>
```

### Including a README in the Package

```xml
<ItemGroup>
    <None Include="README.nuget.md" Pack="true" PackagePath="/" />
</ItemGroup>
```

**Why:** NuGet displays the README when users browse your package, providing usage instructions and documentation.

### Configurable Drop Path

```xml
<NuGetDrop Condition="'$(NuGetDrop)' == ''">$(MSBuildThisFileDirectory)..\artifacts\nuget</NuGetDrop>
```

**Override in CI:**
```powershell
dotnet build -c Release /p:NuGetDrop=D:\CustomPath
```

### Auto-Copy After Build

```xml
<Target Name="PackAndCopy" AfterTargets="Build" Condition="'$(Configuration)' == 'Release' and '$(PackOnPostBuild)' == 'true'">
    <PropertyGroup>
        <NuGetDropDir>$([MSBuild]::EnsureTrailingSlash('$(NuGetDrop)'))</NuGetDropDir>
    </PropertyGroup>
    <MakeDir Directories="$(NuGetDropDir)" />
    <ItemGroup>
        <PackArtifacts Include="$(PackageOutputPath)*.nupkg" />
    </ItemGroup>
    <Message Text="Copying packages to $(NuGetDropDir) : @(PackArtifacts)" Importance="High" />
    <Copy SourceFiles="@(PackArtifacts)" DestinationFolder="$(NuGetDropDir)" SkipUnchangedFiles="false" />
</Target>
```

**Best Practices:**
- ✅ Use `MSBuild::EnsureTrailingSlash` (not `System.IO.Path::TrimEndingDirectorySeparator` - unavailable in MSBuild)
- ✅ Always create destination directory with `<MakeDir>`
- ✅ Log copy operations with `<Message Importance="High">`
- ✅ Set `SkipUnchangedFiles="false"` to ensure fresh copies
- ✅ Make drop path configurable (allow `/p:NuGetDrop=...` overrides)
- ✅ Gate packing with `PackOnPostBuild` property for opt-out capability

### Opt-Out of Packing

```powershell
# Skip packaging for a quick build
dotnet build -c Release /p:PackOnPostBuild=false
```

---

## MSBuild Property Reference

### Built-in Properties

| Property | Example Value | Description |
|----------|--------------|-------------|
| `$(MSBuildThisFileDirectory)` | `D:\DEV\wpf\Globomantics\Globomantics.UI.WPF\` | Directory containing the `.csproj` (with trailing `\`) |
| `$(OutputPath)` | `bin\Release\net8.0-windows\` | Build output folder |
| `$(TargetDir)` | `D:\DEV\wpf\Globomantics\Globomantics.UI.WPF\bin\Release\net8.0-windows\` | Full path to output directory |
| `$(Configuration)` | `Release` or `Debug` | Current build configuration |
| `$(ProjectPath)` | `D:\DEV\wpf\Globomantics\Globomantics.UI.WPF\Globomantics.UI.WPF.csproj` | Full path to project file |

### Custom Properties (from our project)

| Property | Default | Purpose |
|----------|---------|---------|
| `$(PackOnPostBuild)` | `true` | Controls whether `PackAndCopy` target runs |
| `$(NuGetDrop)` | `..\artifacts\nuget` | Where `.nupkg` files are copied |
| `$(NuGetDropDir)` | (computed) | `$(NuGetDrop)` with trailing slash ensured |

### MSBuild Property Functions

```xml
<!-- Ensure trailing slash -->
$([MSBuild]::EnsureTrailingSlash('D:\NuGet'))  → 'D:\NuGet\'

<!-- Combine paths -->
$([System.IO.Path]::Combine('C:\dir', 'file.txt'))  → 'C:\dir\file.txt'

<!-- Get directory name -->
$([System.IO.Path]::GetDirectoryName('C:\dir\file.txt'))  → 'C:\dir'
```

**Important:** Not all .NET methods are available in MSBuild. Use `MSBuild::` functions when possible.

---

## XML Namespaces in XAML

### When Do You Need `xmlns:prefix="..."`?

| What You're Using | Need `xmlns`? | Why? |
|-------------------|--------------|------|
| **Styles/Templates** in ResourceDictionary | ❌ No | Just merge the dictionary |
| **Custom C# Controls** | ✅ Yes | XAML needs to map XML tags to C# classes |
| **Converters/Behaviors** | ✅ Yes | These are C# classes instantiated in XAML |

### Scenario 1: Sharing Styles (No Custom Namespace Needed)

**Globomantics.UI.WPF/Themes/Globomantics.UI.WPF.xaml:**
```xml
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
    <Style x:Key="FancyButtonStyle" TargetType="Button">
        <Setter Property="Background" Value="Blue"/>
    </Style>
</ResourceDictionary>
```

**Dev/App.xaml (Consuming App):**
```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/Globomantics.UI.WPF;component/Themes/Globomantics.UI.WPF.xaml"/>
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

**Any window can now use:**
```xml
<Button Style="{StaticResource FancyButtonStyle}"/>
```

### Scenario 2: Custom Controls (Requires XML Namespace)

**Globomantics.UI.WPF/Controls/GloboButton.cs:**
```csharp
namespace Globomantics.UI.WPF.Controls
{
    public class GloboButton : Button
    {
        public string CustomProperty { get; set; }
    }
}
```

**Dev/MainWindow.xaml:**
```xml
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:gm="clr-namespace:Globomantics.UI.WPF.Controls;assembly=Globomantics.UI.WPF">
    
    <gm:GloboButton Content="Click Me" CustomProperty="Value"/>
    
</Window>
```

**Breakdown:**
- `xmlns:gm` = Declare a prefix `gm` for custom namespace
- `clr-namespace:Globomantics.UI.WPF.Controls` = C# namespace
- `assembly=Globomantics.UI.WPF` = Assembly (`.dll`) name
- `<gm:GloboButton>` = Use the custom control

### Analogy: XML Namespace = C# `using`

**C# Code:**
```csharp
using System.Windows.Controls;  // Now you can write "Button" instead of full name
var btn = new Button();
```

**XAML:**
```xml
xmlns:controls="clr-namespace:System.Windows.Controls;assembly=PresentationFramework"
<!-- Now you can write <controls:Button /> -->
```

---

## Triggers vs VisualStateManager

### When to Use Triggers

**Best For:**
- Simple property changes (hover, focus)
- Styling built-in controls
- MVVM data-driven states (`DataTrigger`)
- Quick animations

**Example: Property Trigger**
```xml
<Style TargetType="Button">
    <Setter Property="Background" Value="LightGray"/>
    <Style.Triggers>
        <Trigger Property="IsMouseOver" Value="True">
            <Setter Property="Background" Value="Blue"/>
        </Trigger>
        <Trigger Property="IsPressed" Value="True">
            <Setter Property="Background" Value="DarkBlue"/>
        </Trigger>
    </Style.Triggers>
</Style>
```

**Example: DataTrigger (ViewModel-driven)**
```xml
<DataTrigger Binding="{Binding IsActive}" Value="True">
    <Setter Property="Background" Value="Green"/>
</DataTrigger>
```

**Example: EventTrigger (Animations)**
```xml
<EventTrigger RoutedEvent="MouseEnter">
    <BeginStoryboard>
        <Storyboard>
            <DoubleAnimation Storyboard.TargetProperty="Opacity" 
                           To="0.7" Duration="0:0:0.2"/>
        </Storyboard>
    </BeginStoryboard>
</EventTrigger>
```

### When to Use VisualStateManager

**Best For:**
- Custom control development
- Complex multi-state scenarios (5+ states)
- Touch/gesture UI (explicit state transitions)
- Cross-platform (Xamarin/UWP/WinUI)
- Organized state groups (CommonStates, FocusStates, ValidationStates)

**Example: VSM in ControlTemplate**
```xml
<ControlTemplate TargetType="Button">
    <Grid x:Name="RootGrid">
        <VisualStateManager.VisualStateGroups>
            <VisualStateGroup x:Name="CommonStates">
                <VisualStateGroup.Transitions>
                    <VisualTransition GeneratedDuration="0:0:0.2"/>
                </VisualStateGroup.Transitions>
                
                <VisualState x:Name="Normal"/>
                
                <VisualState x:Name="MouseOver">
                    <Storyboard>
                        <ColorAnimation Storyboard.TargetName="RootGrid"
                                      Storyboard.TargetProperty="(Grid.Background).(SolidColorBrush.Color)"
                                      To="LightBlue" Duration="0:0:0.2"/>
                    </Storyboard>
                </VisualState>
                
                <VisualState x:Name="Pressed">
                    <Storyboard>
                        <ColorAnimation Storyboard.TargetName="RootGrid"
                                      Storyboard.TargetProperty="(Grid.Background).(SolidColorBrush.Color)"
                                      To="DarkBlue" Duration="0:0:0.1"/>
                    </Storyboard>
                </VisualState>
            </VisualStateGroup>
        </VisualStateManager.VisualStateGroups>
        
        <ContentPresenter/>
    </Grid>
</ControlTemplate>
```

**Code-Behind (Triggering States):**
```csharp
protected override void OnMouseEnter(MouseEventArgs e)
{
    base.OnMouseEnter(e);
    VisualStateManager.GoToState(this, "MouseOver", useTransitions: true);
}

protected override void OnMouseLeave(MouseEventArgs e)
{
    base.OnMouseLeave(e);
    VisualStateManager.GoToState(this, "Normal", useTransitions: true);
}
```

### Decision Matrix

| Scenario | Use Triggers | Use VSM |
|----------|-------------|---------|
| Simple hover effect on Button | ✅ | ❌ Overkill |
| Custom control with 5+ states | ❌ Messy | ✅ |
| MVVM ViewModel-driven state | ✅ DataTrigger | ⚠️ Needs bridge |
| Touch/gesture UI | ❌ | ✅ |
| Reusable control library | ⚠️ Works | ✅ Standard |
| Cross-platform (MAUI) | ❌ | ✅ |

### VSM State Naming Conventions

**Standard WPF State Names:**
- **CommonStates:** `Normal`, `MouseOver`, `Pressed`, `Disabled`
- **FocusStates:** `Focused`, `Unfocused`
- **ValidationStates:** `Valid`, `InvalidFocused`, `InvalidUnfocused`

### Best Practices

✅ **Do:**
- Use Triggers for simple scenarios (hover, focus, data-driven)
- Use VSM for custom controls with complex states
- Organize VSM states into logical groups
- Provide smooth transitions (`<VisualTransition>`)
- Name states consistently (follow WPF conventions)

❌ **Don't:**
- Mix Triggers and VSM in the same template (pick one approach)
- Hardcode state transitions in ViewModels
- Forget to return to "Normal" state
- Put Triggers directly on elements (use Styles instead)

### Recommended Pattern for Globomantics.UI.WPF

**Combine both approaches:**
```xml
<Style x:Key="GloboButtonStyle" TargetType="Button">
    <Setter Property="Template">
        <Setter.Value>
            <ControlTemplate TargetType="Button">
                <Grid x:Name="Root">
                    <!-- VSM for visual interaction states -->
                    <VisualStateManager.VisualStateGroups>
                        <VisualStateGroup x:Name="CommonStates">
                            <VisualState x:Name="Normal"/>
                            <VisualState x:Name="MouseOver">
                                <Storyboard>
                                    <DoubleAnimation Storyboard.TargetName="Root"
                                                   Storyboard.TargetProperty="Opacity"
                                                   To="0.8" Duration="0:0:0.15"/>
                                </Storyboard>
                            </VisualState>
                        </VisualStateGroup>
                    </VisualStateManager.VisualStateGroups>
                    <ContentPresenter/>
                </Grid>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
    
    <!-- DataTriggers for ViewModel-driven states -->
    <Style.Triggers>
        <DataTrigger Binding="{Binding IsActive}" Value="False">
            <Setter Property="Opacity" Value="0.5"/>
        </DataTrigger>
    </Style.Triggers>
</Style>
```

---

## Troubleshooting Common Issues

### Issue 1: PostBuild Pack Command Stuck/Failing

**Symptom:** `dotnet build -c Release` hangs or fails with `MSB3073` error.

**Root Cause:** Original PostBuild Exec ran `dotnet pack` during build, causing timing issues or recursive builds.

**Solution:** Use `GeneratePackageOnBuild=true` instead:
```xml
<PropertyGroup Condition="'$(Configuration)' == 'Release'">
    <GeneratePackageOnBuild>true</GeneratePackageOnBuild>
    <PackageOutputPath>$(OutputPath)</PackageOutputPath>
</PropertyGroup>
```

Remove manual `dotnet pack` from PostBuild target; only keep copy logic.

### Issue 2: `System.IO.Path::TrimEndingDirectorySeparator` Not Found

**Symptom:** Build error: "Static method call syntax invalid" or "Method not found".

**Root Cause:** MSBuild doesn't support all .NET methods; `TrimEndingDirectorySeparator` unavailable.

**Solution:** Use `MSBuild::EnsureTrailingSlash` instead:
```xml
<NuGetDropDir>$([MSBuild]::EnsureTrailingSlash('$(NuGetDrop)'))</NuGetDropDir>
```

### Issue 3: Duplicate Page Item Warning

**Symptom:** "包含了重复的'Page'项... Duplicate items: 'Themes\Globomantics.UI.WPF.xaml'"

**Root Cause:** SDK-style projects with `UseWPF=true` auto-include `*.xaml` as `Page` items. Explicit `<Page Include>` causes duplication.

**Solution:** Remove explicit inclusion:
```xml
<!-- Remove this: -->
<ItemGroup>
    <Page Include="Themes\Globomantics.UI.WPF.xaml" />
</ItemGroup>
```

Or disable auto-inclusion if you need manual control:
```xml
<PropertyGroup>
    <EnableDefaultPageItems>false</EnableDefaultPageItems>
</PropertyGroup>
```

### Issue 4: NuGet Package Not Copied to Drop Location

**Symptom:** Build succeeds, `.nupkg` exists in `bin\Release\`, but not in `artifacts\nuget\`.

**Root Cause:** `PackAndCopy` target not running (condition not met or target order issue).

**Checklist:**
1. Verify building in Release: `-c Release`
2. Check `PackOnPostBuild` is `true` (default)
3. Ensure `AfterTargets="Build"` on target
4. Verify `GeneratePackageOnBuild=true` creates `.nupkg` before copy
5. Check build log for "Copying packages to..." message

**Debug Command:**
```powershell
dotnet msbuild Globomantics.UI.WPF.csproj /t:PackAndCopy /p:Configuration=Release /v:diag
```

### Issue 5: Package Missing README

**Symptom:** NuGet warning: "包 Globomantics.UI.WPF.1.0.0 缺少自述文件"

**Solution:** Ensure both properties are set:
```xml
<PropertyGroup Condition="'$(Configuration)' == 'Release'">
    <PackageReadmeFile>README.nuget.md</PackageReadmeFile>
</PropertyGroup>

<ItemGroup>
    <None Include="README.nuget.md" Pack="true" PackagePath="/" />
</ItemGroup>
```

File must exist at project root: `README.nuget.md`

---

## Quick Reference Commands

```powershell
# Standard Release build (auto-pack + copy)
dotnet build Globomantics.sln -c Release

# Skip packaging
dotnet build Globomantics.sln -c Release /p:PackOnPostBuild=false

# Custom drop location
dotnet build Globomantics.sln -c Release /p:NuGetDrop=D:\CustomPath

# Manual pack (if GeneratePackageOnBuild disabled)
dotnet pack Globomantics.UI.WPF.csproj -c Release --output artifacts\nuget

# Inspect package contents
tar -tf path\to\package.nupkg

# Verify build without execution (dry run)
dotnet build Globomantics.sln -c Release --no-incremental -v:m
```

---

## Project Structure Best Practices

```
Globomantics/
├── Globomantics.sln
├── artifacts/              # Build outputs (not in source control)
│   └── nuget/             # Default .nupkg drop location
├── Dev/                   # Sample/test app
│   ├── App.xaml
│   └── MainWindow.xaml
└── Globomantics.UI.WPF/   # Reusable WPF library
    ├── Globomantics.UI.WPF.csproj
    ├── README.nuget.md    # Package documentation
    ├── Themes/
    │   └── Globomantics.UI.WPF.xaml  # Shared styles/templates
    └── Controls/          # Custom C# controls (if any)
        └── GloboButton.cs
```

**.gitignore additions:**
```
artifacts/
bin/
obj/
*.nupkg
```

---

## Additional Resources

- [MSBuild Property Functions](https://learn.microsoft.com/en-us/visualstudio/msbuild/property-functions)
- [SDK-style Project Reference](https://learn.microsoft.com/en-us/dotnet/core/project-sdk/overview)
- [NuGet Package Metadata](https://learn.microsoft.com/en-us/nuget/create-packages/package-authoring-best-practices)
- [WPF VisualStateManager](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/graphics-multimedia/how-to-use-visual-state-manager)
- [WPF Triggers](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/styling-and-templating)

---

*Document generated: December 15, 2025*  
*Project: Globomantics WPF UI Library*

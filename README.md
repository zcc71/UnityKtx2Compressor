# Unity KTX2 Compressor (WinForms, .NET Framework)

## 项目简介 | Overview
- 这是一个 Unity 纹理资源的批量 KTX2 压缩工具，基于 C# WinForms + .NET Framework 4.8。  
  This is a batch KTX2 compression tool for Unity texture assets, built with C# WinForms + .NET Framework 4.8.
- 工具通过调用 KTX-Software 的 `toktx.exe`，将源图片转换为 `.ktx2`。  
  The tool wraps KTX-Software `toktx.exe` to convert source images to `.ktx2`.

## 功能特性 | Features
- 批量扫描 Unity `Assets`（或任意资源目录）并转换纹理。  
  Batch scan Unity `Assets` (or any source folder) and convert textures.
- 支持编码模式：`ETC1S`、`UASTC`。  
  Supports encoding modes: `ETC1S` and `UASTC`.
- 支持并行压缩（可配置线程/任务数）。  
  Supports parallel compression with configurable worker count.
- 失败自动重试（可配置重试次数）。  
  Supports automatic retry for failed files (configurable retry count).
- 支持生成 mipmap（`--genmipmap`）。  
  Supports mipmap generation (`--genmipmap`).
- 支持增量跳过（输出比输入新时自动跳过）。  
  Supports incremental skip when output is newer than input.
- 可导出 `ktx2_manifest.json`（输入/输出映射）。  
  Can export `ktx2_manifest.json` (input/output mapping).
- 可导出 `ktx2_failed_list.json`（失败清单与错误信息）。  
  Can export `ktx2_failed_list.json` (failed entries and errors).
- 提供 GUI 与 CLI 两种模式。  
  Provides both GUI and CLI modes.
- GUI 内置多语言菜单（切换语言 / 打开语言文件 / 重新加载语言文件）。  
  GUI includes a language menu (switch language / open language file / reload language file).
- 语言文本使用外部 `languages.json`，可直接编辑扩展更多语言。  
  Language strings are stored in external `languages.json`, easy to edit and extend.
- GUI 使用 WinForms Designer 静态界面，方便后续在 VS 里直接拖拽调整。  
  GUI uses a WinForms Designer static layout for easy future editing in Visual Studio.

## 支持输入格式 | Supported Input Formats
`.png`, `.jpg`, `.jpeg`, `.tga`, `.bmp`, `.psd`, `.tif`, `.tiff`, `.gif`, `.hdr`, `.exr`

## 环境要求 | Requirements
- Windows
- Visual Studio 2022（或兼容 MSBuild）  
  Visual Studio 2022 (or compatible MSBuild)
- .NET Framework 4.8
- KTX-Software 的 `toktx.exe`  
  `toktx.exe` from KTX-Software

## 构建方式 | Build
- 使用 Visual Studio 打开 `UnityKtx2Compressor.sln` 并编译。  
  Open `UnityKtx2Compressor.sln` in Visual Studio and build.

## 图形界面使用 | GUI Usage
1. 选择 `toktx.exe` 路径。  
   Select the `toktx.exe` path.
2. 选择 Unity `Assets` 源目录。  
   Select the Unity `Assets` source folder.
3. 选择输出目录。  
   Select the output folder.
4. 配置编码模式与参数（并行数、重试次数、mipmap、manifest 等）。  
   Configure mode/options (parallelism, retry count, mipmap, manifest, etc.).
5. 点击开始压缩。  
   Click start to compress.

输出会保持相对目录结构，仅扩展名改为 `.ktx2`。  
Output keeps the relative folder structure, with extension changed to `.ktx2`.

多语言文件默认位于程序目录下的 `languages.json`。  
Language file is stored at `languages.json` next to the executable by default.

`languages.json` 采用按模块分组的 `sections` 结构（如 `label`、`dialog`、`log`），并支持 `_comment` 说明字段，便于团队协作维护。  
`languages.json` now uses grouped `sections` (for example `label`, `dialog`, `log`) and supports `_comment` notes for easier team maintenance.

结构示例 | Structure example:

```json
{
  "defaultLanguage": "zh-CN",
  "languages": [
    {
      "code": "zh-CN",
      "name": "简体中文",
      "sections": {
        "label": {
          "source": "Unity Assets 目录"
        },
        "dialog": {
          "scanFailed": {
            "title": "扫描失败",
            "message": "扫描源目录失败：{0}"
          }
        }
      }
    }
  ]
}
```

## 命令行使用 | CLI Usage
示例命令 | Example:

```bash
UnityKtx2Compressor.exe --toktx "C:\tools\ktx\toktx.exe" --source "D:\UnityProject\Assets" --output "D:\Build\KTX2" --mode etc1s --parallel 8 --retry 2 --manifest --failed-list
```

查看完整参数：  
For full options:

```bash
UnityKtx2Compressor.exe --help
```

## Unity 集成脚本 | Unity Integration Scripts
位于 `UnityIntegration/`：  
Located under `UnityIntegration/`:

- `UnityIntegration/Ktx2ManifestAsset.cs`
- `UnityIntegration/Editor/Ktx2ManifestImporter.cs`
- `UnityIntegration/Ktx2AddressablesMap.cs`
- `UnityIntegration/Editor/Ktx2AddressablesMapBuilder.cs`

### 1) 导入 Manifest | Import Manifest
1. 复制上述脚本到 Unity 项目（如 `Assets/Scripts/...`）。  
   Copy scripts into your Unity project (for example `Assets/Scripts/...`).
2. 在 Unity 菜单执行：`Tools/KTX2/Import ktx2_manifest.json`。  
   Run in Unity menu: `Tools/KTX2/Import ktx2_manifest.json`.
3. 保存生成的 `Ktx2ManifestAsset`，用于运行时路径查询。  
   Save generated `Ktx2ManifestAsset` for runtime lookup.

### 2) 生成 Addressables 映射 | Build Addressables Map
1. 确保生成的 `.ktx2` 文件位于 Unity 项目 `Assets/...` 下。  
   Ensure generated `.ktx2` files are under Unity `Assets/...`.
2. 在 Unity 菜单执行：`Tools/KTX2/Build Addressables map from ktx2_manifest.json`。  
   Run in Unity menu: `Tools/KTX2/Build Addressables map from ktx2_manifest.json`.
3. 选择包含 `.ktx2` 的根目录并保存 `Ktx2AddressablesMap` 资源。  
   Select the root folder containing `.ktx2` files and save `Ktx2AddressablesMap` asset.
4. 若已安装并配置 Addressables，工具会自动注册 address。  
   If Addressables is installed/configured, the tool auto-registers addresses.

# HomeSketch3D

HomeSketch3D 是一个基于 Unity 的户型图 3D 漫游原型项目。项目当前使用一张 JPG 户型图作为参考，生成粗略的三维户型结构，加入现代中式/新中式风格的大件家具布局，并提供第一人称行走、开门、全屏切换和退出应用等交互能力。

当前目标不是 CAD 级精确建模，而是把户型图快速转成可在 Unity 中运行的 3D 家装漫游场景，方便后续继续校准墙体、门窗、家具和材质。

## 当前状态

- 根据户型图识别出的墙线遮罩重建粗略墙体。
- 使用图纸底部尺寸 `3335 + 2876 + 3319 = 9530mm` 作为横向比例基准。
- 生成 Unity 场景：`Assets/Scenes/HuangHome3D.unity`。
- 底板按户型内部空间裁切，不再铺满整张矩形图片。
- 包含墙体、地面、门、窗、基础大件家具和材质。
- 支持第一人称行走、鼠标视角、开关门、全屏切换、退出应用。

由于源数据是 JPG 截图，不是 CAD/DWG 文件，所以墙体位置、门洞、窗宽、家具摆放仍然是估算结果。

## 环境信息

当前项目使用和测试的环境：

- 操作系统：Ubuntu 22.04 LTS
- Unity Hub：本机已安装
- Unity Editor：`2022.3.62f2c1`
- Unity 修订版本：`2022.3.62f2c1 (92e6e6be66dc)`
- 渲染管线：Unity 内置 3D 模板

Unity 版本记录在：

```text
ProjectSettings/ProjectVersion.txt
```

## Unity 包信息

主要依赖记录在 `Packages/manifest.json` 中，目前包括：

- `com.unity.feature.development`
- `com.unity.textmeshpro`
- `com.unity.timeline`
- `com.unity.visualscripting`
- `com.unity.ugui`
- Unity 内置模块：Physics、UI、Terrain、Animation、Video、XR 等

当前原型不依赖第三方 Asset Store 资源包。

## 项目结构

```text
Assets/
  Editor/
    HuangHomeGenerator.cs          # Unity 编辑器生成器，用于生成 3D 场景
  Scenes/
    HuangHome3D.unity              # 生成后的家装漫游场景
    SampleScene.unity              # Unity 默认示例场景
  Scripts/
    FirstPersonHomeController.cs   # 第一人称行走、鼠标视角、全屏、退出和交互
    DoorInteractable.cs            # 门开关逻辑
  generated_3d/
    source_floorplan.jpg           # 原始户型图参考
    wall_mask.png                  # 用于重建墙体的墙线遮罩
    floorplan_crop.jpg             # 裁剪后的户型图参考
    generator_top_view_unity_oriented.png
    CleanMaterials/                # 当前生成场景使用的材质
    Materials/                     # 旧版/备用生成材质
    README.md                      # 生成资产相关说明

Packages/
  manifest.json
  packages-lock.json

ProjectSettings/
  ProjectVersion.txt
  *.asset
```

## 重新生成场景

在 Unity 中打开项目后，执行菜单：

```text
Tools > Huang Home > Rebuild Clean 3D Scene
```

该操作会重新生成：

```text
Assets/Scenes/HuangHome3D.unity
```

生成器也会把 `HuangHome3D.unity` 写入 Unity Build Settings，作为启用的构建场景。

如果场景没有自动更新，先等待 Unity 脚本编译完成，然后再次执行上面的菜单。

## 运行漫游

打开场景：

```text
Assets/Scenes/HuangHome3D.unity
```

然后在 Unity 中点击 Play，或者使用 Build & Run。

操作方式：

- `WASD`：移动
- 鼠标：控制视角
- `F`：开门 / 关门
- `Esc`：打开菜单并释放鼠标
- 鼠标左键：重新锁定鼠标并继续控制
- `F11`：切换全屏
- `Q`：退出应用
- 菜单按钮 `Quit`：退出应用

## Build & Run

在 Unity 中打开：

```text
File > Build Settings...
```

确认 `Assets/Scenes/HuangHome3D.unity` 已在场景列表中并处于启用状态，然后点击：

```text
Build And Run
```

如果全屏后不方便退出，可以使用：

- `Esc` 打开应用内菜单
- `F11` 退出全屏或切换全屏
- `Q` 或菜单中的 `Quit` 退出应用

## GitHub 远程仓库

目标仓库：

```text
https://github.com/shecannotsee/home-sketch-3d.git
```

本地提交完成后，可以推送：

```bash
git push -u origin main
```

如果远程仓库已经有提交，需要先 pull 或 rebase 后再 push。

## 已知限制

- 当前重建基于 JPG 户型图，不是 CAD/DWG 数据。
- 墙体和门窗坐标来自图像识别和人工语义修正，仍可能有偏差。
- 家具目前是基础几何体，不是最终级别的高质量模型。
- 门的开合、家具布局和材质都属于功能原型。
- Unity 俯视方向已做 Z 轴翻转，使客厅在下方、右侧入户门和厨房位置关系尽量贴近原图。

## 后续方向

- 使用 CAD/DWG/PDF 原图替代 JPG，提高户型重建精度。
- 增加房间名称、尺寸标注和测量辅助线。
- 使用真实家具模型或模块化 prefab 替换基础方块家具。
- 增加灯光预设、材质方案和新中式风格细节。
- 增加俯视截图、校验图或小地图导出功能。

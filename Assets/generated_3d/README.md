# 户型图 3D 粗模

已从 `微信图片_20260513155406.jpg` 生成一版 Unity 可打开的语义粗模，并补了裁切到底户型内的底板、新中式大件家具、可交互门和第一人称控制器。当前场景入口：

- `Assets/Scenes/HuangHome3D.unity`

优先打开这个场景查看效果。当前生成器不再把户型图贴到地面，也不再使用像素条墙体。

## 文件

- `floorplan_rough_3d.obj`: 主模型，已更新为干净语义版；墙体是合并后的规则墙段，门洞留空，窗户独立建模。
- `floorplan_rough_3d.mtl`: OBJ 材质文件。
- `huang_home_clean_semantic.obj`: 同样的干净语义备用 OBJ。
- `huang_home_enhanced.obj`: 现在也同步为干净语义版，保留这个名字是为了兼容旧引用。
- `floorplan_crop.jpg`: 仅作为参考图，不再作为地面贴图使用。
- `clean_semantic_top_view.png`: 干净模型的顶视校验图。
- `Generated/`: Unity 场景使用的地面和墙体 Mesh 资源。
- `CleanMaterials/`: Unity 场景使用的地面、墙、门、窗材质。
- `Assets/Scripts/FirstPersonHomeController.cs`: 第一人称行走和视角控制。
- `Assets/Scripts/DoorInteractable.cs`: 门的开关交互。
- `floorplan_rough_3d_preview.png`: 当前粗模预览图。
- `wall_mask_preview.png`: 红色区域是自动识别出来并拉高成墙体的部分。
- `source_floorplan.jpg`: 原图备份。

## 当前比例

- 平面尺寸按图中底部 `3335 + 2876 + 3319 = 9530mm` 宽度校准。
- 墙体和底板坐标已改为从 `wall_mask.png` 的实际墙线位置换算，俯视轮廓会比旧手工语义坐标更贴近原户型图。
- Unity 坐标已做 Z 轴翻转，使俯视方向符合原图逻辑：客厅在下方，右侧是入户门，入户门上方是厨房，客厅中间向上接通道。
- 墙高默认 `2.80m`。

## Unity 使用

1. 在当前已打开的 Unity 项目里等待脚本刷新完成。
2. 点顶部菜单 `Tools > Huang Home > Rebuild Clean 3D Scene` 重新生成 `Assets/Scenes/HuangHome3D.unity`。
3. 打开 `Assets/Scenes/HuangHome3D.unity`，按 Play 运行。
4. `WASD` 行走，鼠标控制视角，靠近门按 `F` 开关门。
5. `Esc` 打开菜单/释放鼠标，`F11` 切换全屏，`Q` 退出应用。

如果场景没有自动更新，原因通常是 Unity 项目已经被当前编辑器实例锁住，外部命令行不能同时打开项目；在 Unity 里点一次上面的菜单即可。

## 说明

这是按户型图语义重建的粗模：门按开启弧和墙洞判断，窗按外墙短平行线/窗位判断，阳台位置按推拉门或大窗处理。底板由户型内部空间块组成，并做轻微重叠来避免顶视裂缝；非户型外区域不铺地。家具按常见成品尺寸重排，例如 2.2m 沙发、900mm 圆餐桌、1.2/1.35/1.5m 床、550-600mm 深衣柜、600mm 深厨房台面。由于源图是 JPG，不是 CAD，墙段、门窗宽度仍是估算；要做装修级精度，最好补充 CAD/DWG/PDF 原图，或者提供每个房间的实测尺寸和门窗位置。

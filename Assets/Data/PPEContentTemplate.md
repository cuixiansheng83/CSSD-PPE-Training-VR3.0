# PPE Content Template

Use this file as a copy source when filling `PPEItem` fields in the Unity Inspector.
All sequence and training wording must be reviewed against local CSSD and infection-control SOP before production use.

| Item Id | Display Name | Purpose | Protected Area | Attention Notes |
| --- | --- | --- | --- | --- |
| `cap` | 圆帽 | 减少头发、头皮屑或微粒进入操作区域。 | 头发、头皮及耳周区域。 | 佩戴后应完全覆盖头发，避免帽缘松脱。 |
| `surgical_mask` | 医用外科口罩 | 阻隔飞沫和口鼻分泌物，降低交叉污染风险。 | 口、鼻及下颌区域。 | 区分内外面和上下方向，压紧鼻夹，避免触碰污染面。 |
| `face_shield` | 防护面屏 | 阻挡液体飞溅、喷溅和近距离污染物接触面部。 | 眼部、面部及口鼻外侧。 | 面屏应覆盖面部前方，脱卸时避免触碰屏面外侧。 |
| `gloves` | 防护手套 | 降低手部接触污染物或清洗消毒材料时的风险。 | 双手及腕部。 | 按任务选择合适规格，破损或明显污染时及时更换。 |
| `isolation_gown` | 隔离衣 | 减少工作服和皮肤暴露，降低污染物接触风险。 | 躯干、手臂及衣物表面。 | 系紧衣带，袖口与手套衔接，脱卸时注意污染面内卷。 |
| `dedicated_shoes` | 专用鞋 | 降低地面污染物带入或带出指定区域的风险。 | 足部及鞋面。 | 按区域管理要求穿用，离开指定区域前按 SOP 处理。 |

## Example Donning Sequence

Prototype-only example. Configure `DonningManager.donningSequence` in the Unity Inspector.

```text
dedicated_shoes -> cap -> surgical_mask -> isolation_gown -> face_shield -> gloves
```

## Example Doffing Sequence

Prototype-only example. Configure `DoffingManager.doffingSequence` in the Unity Inspector.

```text
gloves -> face_shield -> isolation_gown -> surgical_mask -> cap -> dedicated_shoes
```

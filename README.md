# Hierarchy Color Guide

Unity EditorのHierarchyウィンドウにカラーガイドを追加する拡張機能です。

VRChatアバター制作時にヒューマノイドボーンやメッシュを素早く識別できるようになります。

## 機能

- **ヒューマノイドボーン**: オブジェクト名の右側にオレンジ色の円形アイコンを表示
- **メッシュ**: オブジェクト名の右側にグリーンの円形アイコンを表示
- **縞模様背景**: 行を見やすくするため、交互に背景色を変更

## 対応ボーン名

日本語・英語の様々な命名規則に対応しています：

- Unity標準: `LeftUpperArm`, `RightHand`, `Spine` など
- VRM形式: `J_Bip_L_UpperArm`, `J_Bip_R_Hand` など
- 日本語: `左上腕`, `右手`, `背骨` など
- その他のバリエーション: `Arm_L`, `Hand.R`, `UpperArm_Left` など

## インストール

`HierarchyColor` フォルダを `Assets/Editor/` 以下に配置してください。

```
Assets/
└── Editor/
    └── HierarchyColor/
        ├── Core/
        ├── Categories/
        └── HierarchyColorDrawer.cs
```

## 使い方

インストール後、自動的にHierarchyウィンドウにカラーガイドが表示されます。

設定は不要です。

## 拡張

新しいカテゴリを追加する場合は `IHierarchyCategory` インターフェースを実装し、`HierarchyColorDrawer.cs` の `Categories` リストに追加してください。

```csharp
public class NewCategory : IHierarchyCategory
{
    public string Name => "New Category";
    public int Priority => 40;
    public Color IconColor => new Color(0.5f, 0.5f, 1f);
    
    public bool Matches(GameObject gameObject)
    {
        // 判定ロジック
        return false;
    }
}
```

## ライセンス

MIT License

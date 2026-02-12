using System.Collections.Generic;
using HierarchyColor.Categories;
using HierarchyColor.Core;
using UnityEditor;
using UnityEngine;

namespace HierarchyColor
{
    /// <summary>
    /// ヒエラルキーウィンドウにカラーガイドを描画するクラス
    /// </summary>
    [InitializeOnLoad]
    public static class HierarchyColorDrawer
    {
        // アイコンサイズ
        private const float IconSize = 8f;
        private const float IconPadding = 2f;
        private const float IconSpacing = 3f; // アイコン間のスペース

        // 縞模様の背景色
        private static readonly Color StripeColor = new Color(0.5f, 0.5f, 0.5f, 0.06f);

        // EditorOnly警告アイコンの色（赤）
        private static readonly Color EditorOnlyWarningColor = new Color(1f, 0.231f, 0.188f, 1f); // #FF3B30

        // 円形アイコン用テクスチャ
        private static Texture2D _circleTexture;

        // カテゴリリスト（優先度順に評価される）
        private static readonly List<IHierarchyCategory> Categories = new List<IHierarchyCategory>
        {
            new HumanoidBoneCategory(),
            new MeshCategory(),
        };

        // 行カウンター（縞模様用）
        private static int _rowCounter;
        private static int _lastFrameCount;

        static HierarchyColorDrawer()
        {
            EditorApplication.hierarchyWindowItemOnGUI += OnHierarchyWindowItemOnGUI;
            CreateCircleTexture();
        }

        /// <summary>
        /// 円形テクスチャを生成
        /// </summary>
        private static void CreateCircleTexture()
        {
            int size = 32;
            _circleTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            _circleTexture.filterMode = FilterMode.Bilinear;
            _circleTexture.hideFlags = HideFlags.HideAndDontSave;

            float center = size / 2f;
            float radius = size / 2f - 1f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - center;
                    float dy = y - center;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    if (distance <= radius)
                    {
                        // アンチエイリアス
                        float alpha = Mathf.Clamp01(radius - distance + 0.5f);
                        _circleTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                    else
                    {
                        _circleTexture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            _circleTexture.Apply();
        }

        /// <summary>
        /// ヒエラルキーウィンドウの描画コールバック
        /// </summary>
        private static void OnHierarchyWindowItemOnGUI(int instanceId, Rect selectionRect)
        {
            // フレームが変わったら行カウンターをリセット
            if (Time.frameCount != _lastFrameCount)
            {
                _rowCounter = 0;
                _lastFrameCount = Time.frameCount;
            }

            // 縞模様背景を描画
            DrawStripeBackground(selectionRect);
            _rowCounter++;

            // GameObjectを取得
            var gameObject = EditorUtility.InstanceIDToObject(instanceId) as GameObject;
            if (gameObject == null)
                return;

            // アイコンの基準X座標を計算（オブジェクト名の右端）
            var content = new GUIContent(gameObject.name);
            var labelWidth = EditorStyles.label.CalcSize(content).x;
            float iconX = selectionRect.x + labelWidth + IconPadding + 20;

            // カテゴリアイコンを描画
            var category = HierarchyColorCache.GetCachedCategory(gameObject, Categories);
            if (category != null)
            {
                DrawIcon(selectionRect, iconX, category.IconColor);
                iconX += IconSize + IconSpacing;
            }

            // EditorOnly警告アイコンを描画
            if (IsEditorOnlyAndActive(gameObject))
            {
                DrawIcon(selectionRect, iconX, EditorOnlyWarningColor);
            }
        }

        /// <summary>
        /// 縞模様背景を描画
        /// </summary>
        private static void DrawStripeBackground(Rect selectionRect)
        {
            // 奇数行のみ描画
            if (_rowCounter % 2 == 1)
            {
                // 行全体をカバーするRect
                var fullWidthRect = new Rect(0, selectionRect.y, selectionRect.xMax + 100, selectionRect.height);
                EditorGUI.DrawRect(fullWidthRect, StripeColor);
            }
        }

        /// <summary>
        /// 指定位置にアイコンを描画
        /// </summary>
        private static void DrawIcon(Rect selectionRect, float x, Color color)
        {
            if (_circleTexture == null)
                CreateCircleTexture();

            var iconRect = new Rect(
                x,
                selectionRect.y + (selectionRect.height - IconSize) / 2f,
                IconSize,
                IconSize
            );

            var originalColor = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(iconRect, _circleTexture, ScaleMode.ScaleToFit, true);
            GUI.color = originalColor;
        }

        /// <summary>
        /// EditorOnlyタグが付いておりActiveなオブジェクトかどうか
        /// </summary>
        private static bool IsEditorOnlyAndActive(GameObject gameObject)
        {
            return gameObject.CompareTag("EditorOnly") && gameObject.activeSelf;
        }
    }
}

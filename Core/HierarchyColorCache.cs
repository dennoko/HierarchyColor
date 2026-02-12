using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace HierarchyColor.Core
{
    /// <summary>
    /// ヒエラルキーカラー判定結果のキャッシュ
    /// </summary>
    public static class HierarchyColorCache
    {
        // InstanceID → カテゴリ結果のキャッシュ
        private static readonly Dictionary<int, IHierarchyCategory> _categoryCache = new Dictionary<int, IHierarchyCategory>();
        
        // ヒューマノイドボーンのTransformセット（シーン全体）
        private static readonly HashSet<int> _humanoidBoneInstanceIds = new HashSet<int>();
        
        // キャッシュが有効かどうか
        private static bool _cacheValid = false;
        
        // 最後にキャッシュを構築したシーンパス
        private static string _lastScenePath = string.Empty;

        static HierarchyColorCache()
        {
            EditorApplication.hierarchyChanged += OnHierarchyChanged;
            UnityEditor.SceneManagement.EditorSceneManager.sceneOpened += OnSceneOpened;
            UnityEditor.SceneManagement.EditorSceneManager.sceneClosed += OnSceneClosed;
        }

        private static void OnHierarchyChanged()
        {
            // ヒエラルキー変更時はキャッシュを無効化
            InvalidateCache();
        }

        private static void OnSceneOpened(UnityEngine.SceneManagement.Scene scene, UnityEditor.SceneManagement.OpenSceneMode mode)
        {
            InvalidateCache();
        }

        private static void OnSceneClosed(UnityEngine.SceneManagement.Scene scene)
        {
            InvalidateCache();
        }

        /// <summary>
        /// キャッシュを無効化
        /// </summary>
        public static void InvalidateCache()
        {
            _cacheValid = false;
            _categoryCache.Clear();
            _humanoidBoneInstanceIds.Clear();
        }

        /// <summary>
        /// キャッシュが有効かどうか
        /// </summary>
        public static bool IsCacheValid => _cacheValid;

        /// <summary>
        /// ヒューマノイドボーンキャッシュを構築
        /// </summary>
        public static void BuildHumanoidBoneCache()
        {
            if (_cacheValid)
                return;

            _humanoidBoneInstanceIds.Clear();

            // シーン上の全Animatorを検索
            var animators = Object.FindObjectsOfType<Animator>();
            foreach (var animator in animators)
            {
                if (animator.avatar == null || !animator.avatar.isHuman)
                    continue;

                // 全HumanBodyBonesを取得
                for (int i = 0; i < (int)HumanBodyBones.LastBone; i++)
                {
                    var bone = (HumanBodyBones)i;
                    var boneTransform = animator.GetBoneTransform(bone);
                    if (boneTransform != null)
                    {
                        _humanoidBoneInstanceIds.Add(boneTransform.GetInstanceID());
                    }
                }
            }

            _cacheValid = true;
        }

        /// <summary>
        /// 指定したTransformがヒューマノイドボーンかどうか
        /// </summary>
        public static bool IsHumanoidBone(Transform transform)
        {
            if (!_cacheValid)
                BuildHumanoidBoneCache();

            return _humanoidBoneInstanceIds.Contains(transform.GetInstanceID());
        }

        /// <summary>
        /// 指定したGameObjectのカテゴリを取得（キャッシュ使用）
        /// </summary>
        public static IHierarchyCategory GetCachedCategory(GameObject gameObject, IReadOnlyList<IHierarchyCategory> categories)
        {
            if (gameObject == null)
                return null;

            var instanceId = gameObject.GetInstanceID();

            if (_categoryCache.TryGetValue(instanceId, out var cached))
                return cached;

            // カテゴリを判定
            IHierarchyCategory matchedCategory = null;
            int highestPriority = int.MinValue;

            foreach (var category in categories)
            {
                if (category.Matches(gameObject) && category.Priority > highestPriority)
                {
                    matchedCategory = category;
                    highestPriority = category.Priority;
                }
            }

            _categoryCache[instanceId] = matchedCategory;
            return matchedCategory;
        }
    }
}

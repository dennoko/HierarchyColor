using UnityEngine;

namespace HierarchyColor.Categories
{
    /// <summary>
    /// 通常ボーンカテゴリ
    /// ヒューマノイドボーン以外で、ボーン構造と思われるオブジェクト
    /// （Animator配下でTransformのみを持つ）
    /// </summary>
    public class BoneCategory : IHierarchyCategory
    {
        public string Name => "Bone";
        
        // ヒューマノイドボーンより低い優先度
        public int Priority => 50;
        
        // グレー（控えめな色）
        public Color IconColor => new Color(0.557f, 0.557f, 0.576f, 1f); // #8E8E93

        public bool Matches(GameObject gameObject)
        {
            if (gameObject == null)
                return false;

            // ヒューマノイドボーン名にマッチするならこのカテゴリには該当しない
            if (Core.BoneNameMatcher.IsHumanoidBoneName(gameObject.name))
                return false;

            // Transformのみを持つオブジェクト（他のコンポーネントがあればボーンではない）
            var components = gameObject.GetComponents<Component>();
            if (components.Length != 1) // Transform以外のコンポーネントがある
                return false;

            // Animator配下のオブジェクトのみをボーンとして扱う
            return IsDescendantOfAnimator(gameObject.transform);
        }

        /// <summary>
        /// Animatorを持つ祖先がいるかどうか
        /// </summary>
        private static bool IsDescendantOfAnimator(Transform transform)
        {
            var current = transform.parent;
            while (current != null)
            {
                if (current.GetComponent<Animator>() != null)
                    return true;
                current = current.parent;
            }
            return false;
        }
    }
}

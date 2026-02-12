using System.Text.RegularExpressions;

namespace HierarchyColor.Core
{
    /// <summary>
    /// ボーン名の正規化を行うユーティリティクラス
    /// </summary>
    public static class BoneNameMatcher
    {
        /// <summary>
        /// ボーン名を正規化する
        /// 大文字小文字、数字、スペース、アンダースコア、ドットを統一的に処理
        /// </summary>
        public static string NormalizeBoneName(string name)
        {
            if (string.IsNullOrEmpty(name))
                return string.Empty;

            // 小文字化
            name = name.ToLowerInvariant();

            // "Bone_" プレフィックスを除去
            if (name.StartsWith("bone_"))
                name = name.Substring(5);

            // 数字、スペース、アンダースコア、ドットを除去
            name = Regex.Replace(name, @"[0-9 ._]", "");

            return name;
        }

        /// <summary>
        /// 正規化されたボーン名がヒューマノイドボーンとして認識可能かどうか
        /// </summary>
        public static bool IsHumanoidBoneName(string boneName)
        {
            if (string.IsNullOrEmpty(boneName))
                return false;

            var normalized = NormalizeBoneName(boneName);
            return HumanoidBonePatterns.AllNormalizedBoneNames.Contains(normalized);
        }
    }
}

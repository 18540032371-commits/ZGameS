using UnityEngine;

namespace BlockStars
{
    /// <summary>btn_1 (level-2 modals) and btn_3 (level-1 home) button backgrounds.</summary>
    [CreateAssetMenu(fileName = "UIButtons", menuName = "BlockStars/UIButtons")]
    public class UIButtonSO : ScriptableObject
    {
        public Sprite Btn1;
        public Sprite Btn3;

        public static UIButtonSO Load()
        {
            var so = Resources.Load<UIButtonSO>("UIButtons");
#if UNITY_EDITOR
            if (so == null || so.Btn1 == null || so.Btn3 == null)
                so = LoadFromImages();
#endif
            return so;
        }

#if UNITY_EDITOR
        private static UIButtonSO LoadFromImages()
        {
            var so = CreateInstance<UIButtonSO>();
            so.Btn1 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/btn_1.png");
            so.Btn3 = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Images/btn_3.png");
            return so;
        }
#endif
    }
}

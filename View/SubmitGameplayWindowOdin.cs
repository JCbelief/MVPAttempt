using UnityEngine;
using UnityEditor;
using Sirenix.OdinInspector.Editor;
using Sirenix.OdinInspector;

namespace SubmitGamePlay.MVP
{
    public class SubmitGameplayWindowOdin : OdinEditorWindow
    {
        // MVP核心对象
        private SubmitGameplayPresenter _presenter;

        private string EditorVersion = "v0.9";

        public static void ShowWindow()
        {
            var window = GetWindow<SubmitGameplayWindowOdin>("提交玩法");
            window.minSize = new Vector2(450, 200);
        }

        protected override void OnEnable()
        {
            base.OnEnable();

            _presenter = new SubmitGameplayPresenter();
            ViewPlayName = _presenter.GetGameplayName();
            ViewSubmitDesc = _presenter.GetDescription();

            // 获取版本信息
            EditorVersion = "v0.9";
            TipText = $"编辑器版本：{EditorVersion}";
        }

        #region 布局

        [DisplayAsString(), LabelText("")]
        public string TipText;

        [Title("玩法名称", HorizontalLine = false)]
        [HideLabel]
        [PropertySpace(SpaceBefore = 5, SpaceAfter = 5)]
        public string ViewPlayName;

        [Title("提交说明", HorizontalLine = false)]
        [HideLabel]
        [PropertySpace(SpaceBefore = 5, SpaceAfter = 5)]
        [TextArea(3, 6)]
        public string ViewSubmitDesc;

        [HorizontalGroup("BottomBtn", MarginLeft = 0.5f)]
        [Button("取消", ButtonSizes.Medium)]
        private void CancelButton()
        {
            this.Close();
        }

        [HorizontalGroup("BottomBtn")]
        [Button("提交", ButtonSizes.Medium)]
        [GUIColor(0.2f, 0.6f, 1f)]
        private void SubmitButton()
        {
            _presenter.SyncInput(ViewPlayName, ViewSubmitDesc);
            _presenter.DoSubmit();
        }
        #endregion
    }
}
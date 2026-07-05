using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SubmitGamePlay.MVP
{
    public class SubmitGameplayPresenter
    {
        private SubmitGameplayModel _model;

        public SubmitGameplayPresenter()
        {
            _model = new SubmitGameplayModel();
        }

        public string GetGameplayName() => _model.GameplayName;
        public string GetDescription() => _model.Description;

        public void SyncInput(string GameplayName, string Description)
        {
            _model.GameplayName = GameplayName;
            _model.Description = Description;
        }

        public void DoSubmit()
        {
            // 校验

            // 提交
            EditorUtility.DisplayDialog("提交成功", $"玩法:{_model.GameplayName}\n说明:{_model.Description}", "完成");
        }
    }
}

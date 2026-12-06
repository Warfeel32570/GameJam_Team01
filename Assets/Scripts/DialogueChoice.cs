using System;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    private enum RouteFlag
    {
        None,
        TookShower,
        CameThroughForest,
        CameThroughMirror
    }

    [SerializeField] private string text;
    [SerializeField] private RouteFlag routeFlag;
    [SerializeField] private bool flagValue = true;
    [SerializeField] private string sceneName;
    [SerializeField] private DialogueLine[] followUp;

    public string Text => text;
    public string SceneName => sceneName;
    public DialogueLine[] FollowUp => followUp;

    public void ApplyRouteFlag()
    {
        GameManager game = GameManager.instance;
        if (game == null)
            return;

        switch (routeFlag)
        {
            case RouteFlag.TookShower:
                game.tookShower = flagValue;
                game.isNaked = flagValue;
                break;
            case RouteFlag.CameThroughForest:
                game.cameThroughForest = flagValue;
                break;
            case RouteFlag.CameThroughMirror:
                game.cameThroughMirror = flagValue;
                break;
        }
    }
}

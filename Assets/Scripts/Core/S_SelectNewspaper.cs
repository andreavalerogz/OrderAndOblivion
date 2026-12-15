using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static GameManager;

public class S_SelectNewspaper : MonoBehaviour
{
    [SerializeField] private List<SO_Headline> gameOverHeadlines;

    public SO_Headline selectHeadline()
    {
        List<SO_Headline> headlines = GameManager.instance.currentWorkDay.headlinesInWorkDay;
        List<SO_Headline> trueHeadlines = new List<SO_Headline>();
        SO_Headline auxHL = null;
        int higherpriority = 0;

        foreach (SO_Headline headline in headlines)
        {
            if(headline.hasBookCondition)
            {
                if (headline.checkConditionByBook())
                {
                    trueHeadlines.Add(headline);
                }
            }
            else
            {
                if(headline.condition)
                {
                    trueHeadlines.Add(headline);
                }
            }
        }

        foreach (SO_Headline headline in trueHeadlines)
        {
            if (headline.priority > higherpriority)
            {
                auxHL = headline;
                higherpriority = headline.priority;
            }
        }

        return auxHL;
    }

    public SO_Headline gameOverHeadline(GAMEOVER_REASON reason)
    {
        switch (reason)
        {
            case GAMEOVER_REASON.Arrested:
                return gameOverHeadlines[0];
            case GAMEOVER_REASON.Oblivion:
                return gameOverHeadlines[1];
            case GAMEOVER_REASON.Revolution:
                return gameOverHeadlines[2];
        }
        return null;
    }
}

using System.Collections.Generic;
using UnityEngine;

public class S_SelectNewspaper : MonoBehaviour
{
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
}

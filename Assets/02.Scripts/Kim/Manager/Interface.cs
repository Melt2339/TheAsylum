using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface Iinteractions
{
     void Interactive(Transform player, Transform interaction, ref bool stopUpdate);

     void OnHover();
     void OnHoverExit();
}

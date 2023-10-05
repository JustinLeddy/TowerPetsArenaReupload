using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISupportable
{
    public void ReceiveSupport(int level);
    public void LoseSupport();
    
}

using FishNet.Serializing.Helping;
using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class AmbianceManager : MonoBehaviour
{
    public LightManager ambiance;

    public float changeTps = 5f;

    void Start()
    {
        StartCoroutine(Changeambiance());
    }

    IEnumerator Changeambiance()
    {
        while (true)
        {
            //ambiance.MorningSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.AfternoonSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.NightSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.MorningRomSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.AfternoonRomSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.NightRomSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.MorningHorSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.AfternoonHorSet();
            //yield return new WaitForSeconds(changeTps);
            //ambiance.NightHorSet();
            //yield return new WaitForSeconds(changeTps);
            ambiance.MorningDraSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.AfternoonDraSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.NightDraSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.MorningFanSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.AfternoonFanSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.NightFanSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.MorningHisSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.AfternoonHisSet();
            yield return new WaitForSeconds(changeTps);
            ambiance.NightHisSet();
            yield return new WaitForSeconds(changeTps);
        }
        
    }
}

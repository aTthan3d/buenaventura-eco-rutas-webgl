using UnityEngine;

public class DebugPlayBones : MonoBehaviour
{
    private float timer = 0f;
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > 1.0f)
        {
            timer = 0f;
            Transform head = transform.Find("Armature/mixamorig:Hips/mixamorig:Spine/mixamorig:Spine1/mixamorig:Spine2/mixamorig:Neck/mixamorig:Head");
            Transform hips = transform.Find("Armature/mixamorig:Hips");
            Transform lFoot = transform.Find("Armature/mixamorig:Hips/mixamorig:LeftUpLeg/mixamorig:LeftLeg/mixamorig:LeftFoot");
            Transform model = transform.Find("model");
            Debug.Log($"[PLAY BONES] Hips Y: {hips?.position.y:F2}, Head Y: {head?.position.y:F2}, LFoot Y: {lFoot?.position.y:F2}, Player Y: {transform.position.y:F2}");
        }
    }
}

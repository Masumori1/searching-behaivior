using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SprCs;
using SprUnity;

public class GetContact : MonoBehaviour
{
    public PHSolidBehaviour floor;
    public PHSolidBehaviour foot1;
    public PHSolidBehaviour foot2;
    Vec3d totalForceL = new Vec3d();
    Vec3d totalForceR = new Vec3d();

    void FixedUpdate()
    {
        PHSceneIf phScene1 = foot1.phScene;
        PHSceneIf phScene2 = foot2.phScene;
        // Vec3d totalForce = new Vec3d();

        // For every contact points...
        int count1 = 0;
        int count2 = 0;
        for (int i = 0; i < phScene1.NContacts(); i++)
        {
            PHContactPointIf contactPoint = phScene1.GetContact(i);

            // Check that this contact is between foot and floor
            if (
               (contactPoint.GetPlugSolid() == floor.phSolid && contactPoint.GetSocketSolid() == foot1.phSolid) ||
               (contactPoint.GetPlugSolid() == foot1.phSolid && contactPoint.GetSocketSolid() == floor.phSolid)
                )
            {
                // Get Contact Force on this Contact Point
                Vec3d force = new Vec3d();
                Vec3d torque = new Vec3d();
                contactPoint.GetConstraintForce(force, torque);

                // To World Coordinate
                Posed plugPose = new Posed();
                contactPoint.GetPlugPose(plugPose);

                force = contactPoint.GetPlugSolid().GetPose().Ori() * (plugPose.Ori() * force);
                // Debug.Log("plugPose.Ori() = " + plugPose.Ori());
                // Debug.Log("contactPoint.GetPlugSolid().GetPose().Ori() = " + contactPoint.GetPlugSolid().GetPose().Ori());

                // Sum up
                totalForceR += force;
                //  Gettotalforce();
                // Contact Position
                Vec3d contactPosition = contactPoint.GetPlugSolid().GetPose() * plugPose.Pos();
                //  Debug.Log("contactPoint.GetPlugSolid().GetPose() = " + contactPoint.GetPlugSolid().GetPose());
                //  Debug.Log("plugPose.Pos() = " + plugPose.Pos());

                //  Debug.Log(count1 + " : Force = " + force + ", Position = " + contactPosition);
                count1++;
            }
        }
        for (int i = 0; i < phScene2.NContacts(); i++)
        {
            PHContactPointIf contactPoint2 = phScene2.GetContact(i);

            // Check that this contact is between foot and floor
            if (
               (contactPoint2.GetPlugSolid() == floor.phSolid && contactPoint2.GetSocketSolid() == foot2.phSolid) ||
               (contactPoint2.GetPlugSolid() == foot2.phSolid && contactPoint2.GetSocketSolid() == floor.phSolid)
                )
            {
                // Get Contact Force on this Contact Point
                Vec3d force2 = new Vec3d();
                Vec3d torque2 = new Vec3d();
                contactPoint2.GetConstraintForce(force2, torque2);

                // To World Coordinate
                Posed plugPose2 = new Posed();
                contactPoint2.GetPlugPose(plugPose2);

                force2 = contactPoint2.GetPlugSolid().GetPose().Ori() * (plugPose2.Ori() * force2);
                // Debug.Log("plugPose.Ori() = " + plugPose.Ori());
                // Debug.Log("contactPoint.GetPlugSolid().GetPose().Ori() = " + contactPoint.GetPlugSolid().GetPose().Ori());

                // Sum up
                totalForceL -= force2;
                //  Gettotalforce();
                // Contact Position
                Vec3d contactPosition2 = contactPoint2.GetPlugSolid().GetPose() * plugPose2.Pos();
                //  Debug.Log("contactPoint.GetPlugSolid().GetPose() = " + contactPoint.GetPlugSolid().GetPose());
                //  Debug.Log("plugPose.Pos() = " + plugPose.Pos());

                //   Debug.Log(count2 + " : Force = " + force2 + ", Position = " + contactPosition2);
                count2++;
            }
        }

        Debug.Log("Total ForceR = " + totalForceR);
        Debug.Log("Total ForceL = " + totalForceL);
    }

    public Vec3d GettotalforceRightFoot()
    {
        return totalForceR;
    }
    public Vec3d GettotalforceLeftFoot()
    {
        return totalForceL;
    }
    public void SettotalforceRightFoot()
    {
        totalForceR = new Vec3d(0, 0, 0);
    }
    public void SettotalforceLeftFoot()
    {
        totalForceL = new Vec3d(0, 0, 0);
    }
}

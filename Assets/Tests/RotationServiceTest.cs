
using Character.Models;
using Character.Services;
using NUnit.Framework;
using UnityEngine;

public class RotationServiceTest
{
    [Test]
    public void rotate___X0_Y1_Z0___Return_X0_Y1_Z0()
    {
        //arange
        RotationModel rotationModel = new RotationModel();
        RotationService rotationService = new RotationService(rotationModel);
        Vector3 direction = Vector3.up;
        float softTime = 1000f;
        Vector3 expected = Vector3.up;
        //act
        Vector3 actual = rotationService.rotate(direction, softTime).eulerAngles;
        //assert
        Assert.AreEqual(expected, actual);
    }
}

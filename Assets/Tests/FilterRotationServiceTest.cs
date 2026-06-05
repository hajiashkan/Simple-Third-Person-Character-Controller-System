using NUnit.Framework;
using UnityEngine;
using Character.Services;
using Character.Models;

public class FilterRotationServiceTest
{
    [Test]
    public void getCameraTargetRotation___X50_Y10____Return_X40_Y10_Z0()
    {
        //arange
        CameraModel cameraModel = new CameraModel();
        IFilterRotation filterRotationService = new FilterRotationService();
        float minRotateX = -10;
        float maxRotateX = 40;
        Vector2 example = new Vector2(50, 10);
        Vector3 expected = new Vector3(40, 10, 0);
        //act
        Vector3 actual = filterRotationService.getCameraTargetRotation(cameraModel, example, minRotateX, maxRotateX);
        //assert  
        Assert.AreEqual(expected, actual);
    }

    [Test]
    public void getCameraDirection___X40_Y10_Z50____Return_X0_Y10_Z0()
    {
        //arange
        CameraModel cameraModel = new CameraModel();
        IFilterRotation filterRotationService = new FilterRotationService();
        cameraModel.cameraTargetRotation = new Vector3(40, 10, 50);
        Vector3 expected = new Vector3(0, 10, 0);
        //act
        Vector3 actual = filterRotationService.getCameraDirection(cameraModel);
        //assert  
        Assert.AreEqual(expected, actual);
    }
}

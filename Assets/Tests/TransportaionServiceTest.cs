using Character.Models;
using Character.Services;
using NUnit.Framework;
using UnityEngine;

public class TransportaionServiceTest
{
    [Test]
    public void move___X0_Y1_Z0___Return_X0_Y1_Z0()
    {
        //arange
        TransportaionModel transportaionModel = new TransportaionModel();
        ITransportaion transportaion = new TransportaionService(transportaionModel);
        Vector3 direction = Vector3.up;
        float softTime = 1000f;
        Vector3 expected = Vector3.up;
        //act
        Vector3 actual = transportaion.move(direction, softTime);
        //assert
        Assert.AreEqual(expected, actual);
    }
}

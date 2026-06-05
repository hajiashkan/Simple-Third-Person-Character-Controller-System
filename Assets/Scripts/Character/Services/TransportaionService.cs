//adress in unity : Assets > Scripts > Character> Service
using UnityEngine;
using Character.Models;

namespace Character.Services
{
    public class TransportaionService : ITransportaion
    {
        private TransportaionModel transportaionModel;
        public TransportaionService(TransportaionModel transportaionModel)
        {
            this.transportaionModel = transportaionModel;
        }
        public Vector3 move(Vector3 direction, float softTime)
        {
            transportaionModel.resultTargetMove = Vector3.Lerp(transportaionModel.resultTargetMove, direction, softTime * Time.deltaTime);
            return transportaionModel.resultTargetMove;
        }
    }
}
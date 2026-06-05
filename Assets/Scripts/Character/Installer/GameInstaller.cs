//adress in unity : Assets > Scripts > Character> Installer
using UnityEngine;
using Character.Services;
using Character.Presenter;
using Character.Models;
using Character.View;
public class GameInstaller : MonoBehaviour
{
    [SerializeField] CameraView cameraView;
    [SerializeField] Transform cameraTransform;
    [SerializeField] InputsView inputView;
    [SerializeField] CharacterView characterView;
    [SerializeField] CharacterController characterController;

    private ICameraPresenter cameraPresenter;
    private IMovementPresenter movementPresenter;
    private IInputPresenter inputPresenter;

    private ITransportaion transportaionServiceForCamera;
    private ITransportaion transportaionServiceForCharacter;
    private IRotation rotationServiceForCamera;
    private IRotation rotationServiceForCharacter;
    private IFilterRotation filterRotationService;
    private IInputChecker inputCheckerService;
    private CameraModel cameraModel;
    private void Awake()
    {
        transportaionServiceForCamera = new TransportaionService(new TransportaionModel());
        transportaionServiceForCharacter = new TransportaionService(new TransportaionModel());

        rotationServiceForCamera = new RotationService(new RotationModel());
        rotationServiceForCharacter = new RotationService(new RotationModel());

        filterRotationService = new FilterRotationService();
        inputCheckerService = new InputCheckerService(new InputModel());
        cameraModel = new CameraModel();

        cameraPresenter = new CameraPresenter(cameraModel, inputView, cameraTransform, transportaionServiceForCamera, rotationServiceForCamera, filterRotationService);
        movementPresenter = new MovementPresenter(cameraModel, inputView, characterController, transportaionServiceForCharacter, rotationServiceForCharacter, filterRotationService);
        inputPresenter = new InputPresenter(inputCheckerService);

        cameraView.Initialize(cameraPresenter);
        characterView.Initialize(movementPresenter);
        inputView.Initialize(inputPresenter);

    }
}
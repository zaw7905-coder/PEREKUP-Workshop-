# Сборка тестовой сцены

1. Создайте сцену `Workshop`.
2. Добавьте Plane с масштабом примерно (5, 1, 5), несколько Cube как стены и стол.
3. Создайте пустой объект `GameRoot`, добавьте `GameBootstrap`.
4. Создайте Capsule `Player`, добавьте `CharacterController` и `FirstPersonPlayer`.
5. Добавьте дочернюю Camera на высоте около 1.6 м; назначьте её в поле View Camera.
6. Добавьте на камеру `PlayerInteractor`.
7. Создайте Cube `PhoneOffer` на столе, добавьте Collider, `DeviceOffer` и `WorldInteractable`.
8. В `DeviceOffer` укажите ID модели и цену предложения.
9. Запустите сцену. В редакторе используйте WASD, правую кнопку мыши и E.

Это временный blockout. Он не содержит финальных моделей, освещения, анимаций, мобильного HUD или готового Android UI.

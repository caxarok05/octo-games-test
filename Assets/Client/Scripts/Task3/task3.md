Unity Components Question

Popup я бы собирал внутри обычного Canvas. 
Для popup сделал бы отдельный PopupRoot, который растянут на весь экран. 
В него уже можно грузить сам popup. Внутри popup prefab я бы сделал BackgroundOverlay и PopupPanel. 
BackgroundOverlay это Image с включенным Raycast Target, он затемняет экран и блокирует клики по UI который находится под popup. 
PopupPanel тоже использует Image как background. Внутри панели лежат TitleText, BodyText и ButtonsContainer. 
Для текста я использую TMPro-Text, потому что он удобнее и лучше подходит для нормального UI чем старый Unity Text. 
ButtonsContainer я сделал через HorizontalLayoutGroup. Кнопки не должны быть захардкожены под конкретный popup. 
Presenter создает нужное количество кнопок через UIFactory, от 1 до 5, а layout сам нормально расставляет их внутри контейнера. 
Сама кнопка это отдельный prefab с Button, Image и TMPro-Text. PopupButtonView просто оборачивает Unity Button и наружу отдает событие Clicked.
PopupView хранит ссылки на title, body и buttons container. Логика callback, создания кнопок и закрытия popup остается в Presenter.

Я использовал MVP потому что для UI это довольно удобный подход. 
View отвечает только за Unity components и отображение. 
Presenter подписывает callbacks и управляет состоянием. 
Из-за этого prefab остается простым, а логика не размазывается по MonoBehaviour.

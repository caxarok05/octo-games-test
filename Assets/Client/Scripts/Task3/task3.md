Unity Components Question

Popup я бы собирал внутри обычного Canvas. 
Для popup сделал бы отдельный PopupRoot, который растянут на весь экран. 
В него уже можно грузить сам popup. Внутри popup prefab я бы сделал BackgroundOverlay и PopupPanel. 
BackgroundOverlay это Image с включенным Raycast Target, он затемняет экран и блокирует клики по UI который находится под popup. 
PopupPanel тоже использует Image как background. Внутри панели лежат TitleText, BodyText и ButtonsContainer. 
Для самого popup я бы еще использовал CanvasGroup, потому что через него удобно делать show hide, управлять interactable, blocksRaycasts и потом нормально добавить fade animation без лишней логики.

Для текста я использую TMPro-Text, потому что он удобнее и лучше подходит для нормального UI чем старый Unity Text. 
ButtonsContainer я сделал через HorizontalLayoutGroup. Для кнопок я бы еще использовал LayoutElement, особенно когда кнопок больше одной. Так можно задать preferred width, min width и flexible width, чтобы кнопки не разъезжались на разных разрешениях.
Кнопки не должны быть захардкожены под конкретный popup.
PopupFactory создает popup, а Presenter уже создает нужное количество кнопок через фабрику, от 1 до 5, а layout сам нормально расставляет их внутри контейнера.
Сама кнопка это отдельный prefab с Button, Image и TMPro-Text. PopupButtonView просто оборачивает Unity Button и наружу отдает событие Clicked.
PopupView хранит ссылки на title, body и buttons container. Логика callback, создания кнопок и закрытия popup остается в Presenter.

Я использовал MVP потому что для UI это довольно удобный подход. 
View отвечает только за Unity components и отображение. 
Presenter подписывает callbacks и управляет состоянием. 
Из-за этого prefab остается простым, а логика не размазывается по MonoBehaviour.
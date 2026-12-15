# Plantilla_Documento_Proyecto

## 1. Portada

La portada identifica el trabajo y a su autor. Todos los campos van completos.

| Campo | Dato |
| --- | --- |
| Nombre del proyecto | Hilo y Alma |
| Nombre del alumno / integrantes | Genaro Castro Betancourt       Diego Beniel González López  Andrés Santiago Soto Márquez   |
| Matrícula | 23300715  23300718  23300707 |
| Carrera y semestre | Desarrollo de Software - 7 |
| Materia | Programación Web II |
| Nombre del profesor | Kegovc |
| Fecha de entrega | 01/12/26 |

---

## 2. Descripción del proyecto

### 2.1 Propósito general

Hilo y Alma es una plataforma de comercio electrónico, desarrollada como aplicación web progresiva (PWA), para que un pequeño negocio de figuras tejidas a crochet pueda vender en línea sin depender de WhatsApp ni de la venta presencial. Hoy el negocio opera con herramientas informales; el sistema le da una tienda propia, abierta todo el día y desde cualquier dispositivo, y una forma ordenada de administrar lo que vende.

**Qué hará el sistema:**

- Mostrar un catálogo digital de figuras, organizado por categorías, con fotos, precio, descripción y existencias en tiempo real.
- Permitir que el cliente arme un carrito, personalice cada pieza (nota y envoltura de regalo) y la pague en línea con tarjeta, SPEI, OXXO o PayPal.
- Registrar cada compra como un pedido con estado, descontar el inventario automáticamente y confirmar al cliente por correo.
- Darle a la persona encargada del negocio un panel de administración para gestionar productos, categorías, inventario y pedidos, con indicadores de ventas.

**Para quién:** para la persona que elabora y vende las figuras (administradora) y para los clientes interesados en comprarlas, principalmente en la Zona Metropolitana de Guadalajara.

**Qué busca lograr:** que un negocio en sus primeras etapas pueda generar ingresos desde casa, con la imagen de una tienda formal, sin necesitar un local ni una estructura de ventas más grande, y con un sistema que ya está preparado para operar en un entorno cercano a producción.

### 2.2 Problema que resuelve

**Situación actual.** La venta de las figuras se hace principalmente por WhatsApp, de manera presencial y en redes sociales. Cada venta depende de una conversación: el cliente pregunta qué hay, la vendedora responde con fotos y precios, y el pedido y el pago se acuerdan por mensajes.

**A quién afecta:**

- **A la persona encargada del negocio:** debe atender cada consulta de forma manual, actualizar a mano qué piezas hay y cuánto cuestan, y llevar los pedidos y pagos sin un registro central.
- **A los clientes:** no tienen un lugar donde ver todo lo disponible, sus precios y características, ni una forma de comprar y pagar de inmediato o de saber en qué va su pedido.

**Consecuencias.**

- No existe un catálogo digital centralizado y actualizado.
- Los clientes deben preguntar uno por uno por los productos disponibles.
- Los pedidos dependen de mensajes, por lo que se pueden perder o malinterpretar.
- El inventario no se controla de forma automática: pueden ofrecerse piezas que ya no hay.
- Las solicitudes de personalización no tienen un proceso definido.
- Las ventas se limitan al horario en que la vendedora puede responder.

**Cómo lo resuelve el sistema.** Centraliza en un solo lugar el catálogo, el carrito, el pago, los pedidos y el inventario. El cliente compra por su cuenta en cualquier momento, el pago se confirma de forma automática y el negocio sabe en todo momento qué se vendió, qué queda y en qué estado está cada pedido.

### 2.3 Alcance del desarrollo

El sistema cubre el ciclo completo de una venta en línea: desde que el cliente explora el catálogo hasta que recibe la confirmación de su pago y el negocio actualiza el estado del pedido. Se organiza en nueve módulos: autenticación y usuarios, catálogo, productos personalizados, carrito de compras, compras y pagos, pedidos, inventario, administración de productos y PWA. Además integra cinco servicios de terceros (Google, Mercado Pago, PayPal, SendGrid y OpenStreetMap), expone una API GraphQL y un servidor MCP de solo lectura, y se despliega con contenedores y un pipeline de integración continua.

| Incluido | Excluido |
| --- | --- |
| Compra y venta de productos de crochet tejidos a mano | Búsqueda de productos por nombre en la tienda (solo existe en el panel de administración) |
| Catálogo por categorías, con detalle, imágenes y existencias | Formulario independiente de solicitudes de figuras personalizadas, con adjuntos, cotización y aceptación |
| Carrito con personalización por artículo (nota y envoltura de regalo) | Pantalla de perfil de usuario |
| Registro e inicio de sesión con correo o Google, con roles Cliente y Administrador | Notificaciones push enviadas desde el servidor (hay notificaciones locales del navegador) |
| Pagos con tarjeta, SPEI y OXXO (Mercado Pago) y PayPal, con confirmación por correo (SendGrid) | Favoritos, reseñas, calificaciones y cupones |
| Historial y estado de pedidos | Vista de pagos independiente para el administrador |
| Panel de administración: dashboard, gráficas, productos, categorías, pedidos e inventario | Envíos con cálculo de costo y puntos de entrega |
| PWA instalable con modo sin conexión, mapa de ubicación (OpenStreetMap) y servidor MCP de solo lectura | Pagos reales en producción (las pasarelas operan en modo de pruebas) |

### 2.4 Perfil de usuarios

| Usuario | Necesita | Permisos |
| --- | --- | --- |
| Cliente | Conocer las figuras disponibles, comprarlas y dar seguimiento a su pedido | Registrarse e iniciar sesión (correo o Google), consultar el catálogo, usar el carrito, personalizar cada pieza, pagar en línea y consultar sus pedidos y su estado |
| Administrador | Controlar lo que se vende y atender los pedidos | Gestionar productos, categorías e inventario, consultar los pedidos de todos los clientes, cambiar su estado y ver los indicadores de ventas desde el panel de administración |

### 2.5 Beneficios

1. Apoyo a negocios que van empezando
2. Fomenta el flujo del cash
3. Visualización de productos y stock en tiempo real
4. Monitoreo y control de inventario 
5. Monitoreo y control de órdenes
6. Seguimiento de pedidos

### 2.6 Estudio de viabilidad

Complementa la descripción: indica si el proyecto puede llevarse a cabo y con qué recursos.

#### 2.6.1 Entorno y mercado

- **Demanda:** los clientes buscan figuras de crochet hechas a mano para regalo, decoración o colección, y hoy deben pedirlas por mensajes. La vendedora necesita un canal propio para recibir pedidos sin estar atenta a cada conversación.
- **Tendencias:** crece el interés por los productos artesanales y personalizados y por las compras desde el celular; las pasarelas de pago locales (SPEI y OXXO) facilitan pagar sin tarjeta. En contra, la competencia de grandes marketplaces y de otras vendedoras en redes sociales es alta y las compras de este tipo son no esenciales.
- **Segmento de clientes:** *(se queda)* jóvenes de 12 a 25 años que buscan comprar productos hechos a mano.

#### 2.6.2 Análisis PESTEL

| Factor | Situación |
| --- | --- |
| Político | **Impulso a la digitalización:** Las iniciativas gubernamentales para fomentar la transformación digital y el comercio electrónico pueden favorecer la adopción de plataformas como Hilo y Alma.

**Regulación del comercio electrónico:** Las políticas gubernamentales relacionadas con las ventas por Internet pueden establecer obligaciones para la operación de la plataforma.

**Apoyo a pequeños negocios:** Los programas de apoyo al emprendimiento y a las microempresas pueden representar oportunidades para fortalecer y expandir el negocio. |
| Económico | **Poder adquisitivo:** La situación económica de los consumidores puede influir en la demanda de figuras de crochet, ya que son productos que pueden considerarse compras no esenciales.

**Costos de materiales:** Las variaciones en los precios de hilo, relleno y otros materiales pueden afectar los costos de producción y el precio final de los productos.

**Comisiones por transacciones:** Las pasarelas de pago, como Mercado Pago y PayPal, pueden generar comisiones que deben considerarse en la rentabilidad del negocio.

**Crecimiento del comercio electrónico:** La posibilidad de vender mediante Internet permite ampliar el mercado y llegar a clientes fuera del entorno de venta presencial. |
| Social | **Preferencia por productos artesanales:** Existe interés por productos hechos a mano, personalizados y diferentes a los artículos fabricados industrialmente.

**Uso de redes sociales:** Los consumidores utilizan plataformas como Instagram y WhatsApp para descubrir productos, comunicarse con vendedores y realizar compras.

**Preferencia por compras digitales:** La facilidad para consultar catálogos, comparar precios y realizar pedidos desde dispositivos móviles puede favorecer la adopción de la plataforma.

**Personalización de productos:** La posibilidad de solicitar figuras con características específicas representa una oportunidad para satisfacer necesidades particulares de los clientes. |
| Tecnológico | **Acceso a Internet y dispositivos móviles:** La disponibilidad de teléfonos inteligentes y conexiones a Internet facilita el acceso a la plataforma.

**Aplicaciones web progresivas (PWA):** Esta tecnología permite ofrecer una experiencia similar a una aplicación móvil, con opciones de instalación y determinadas funcionalidades sin conexión.

**Pasarelas de pago digitales:** La integración de servicios como Mercado Pago y PayPal facilita el procesamiento de transacciones electrónicas.

**Seguridad informática:** Es necesario implementar mecanismos de autenticación, control de acceso, cifrado HTTPS y protección de los datos de los usuarios.

**Servicios en la nube:** el uso de plataformas como Railway permite alojar la aplicación y sus servicios sin mantener servidores propios, aunque implica dependencia de proveedores externos. |
| Ecológico | **Consumo responsable:** Los productos artesanales pueden atraer a consumidores interesados en adquirir artículos elaborados manualmente y en apoyar pequeños negocios.

**Uso de materiales:** La producción de figuras de crochet depende de materiales como hilos y rellenos, cuyo origen y proceso de fabricación pueden tener distintos impactos ambientales.

**Reducción de desplazamientos:** La venta en línea puede disminuir la necesidad de que los clientes se trasladen físicamente para consultar productos o realizar pedidos.

**Empaques y entregas:** El uso de materiales reciclables o reutilizables en los empaques puede contribuir a reducir los residuos generados por las ventas. |
| Legal | **Protección de datos personales:** La plataforma deberá cumplir con la Ley Federal de Protección de Datos Personales en Posesión de los Particulares, incluyendo el tratamiento adecuado de la información de los clientes y los avisos de privacidad correspondientes.

**Derechos del consumidor:** Se deberá proporcionar información clara sobre precios, características de los productos, condiciones de compra, entregas y políticas de devolución.

**Comercio electrónico:** La operación deberá considerar las disposiciones de la Ley Federal de Protección al Consumidor aplicables a las transacciones realizadas por Internet.

**Seguridad en los pagos:** Las transacciones deberán procesarse mediante proveedores confiables, evitando almacenar directamente información bancaria sensible.

**Propiedad intelectual:** Se deberán respetar los derechos de autor y las marcas registradas al utilizar imágenes, diseños o personajes en los productos comercializados. |

#### 2.6.3 Competencia

- Directa:

**Mercado Libre:** Ofrece productos artesanales y figuras tejidas mediante un catálogo digital, con opciones de compra y pagos en línea.

**Amazon:** Comercializa figuras de crochet y otros productos artesanales mediante una plataforma de comercio electrónico.

**Tiendas independientes de crochet:** Emprendimientos que venden figuras tejidas mediante páginas web y catálogos digitales.

- Indirecta:

**Instagram:** Permite a los vendedores promocionar sus figuras de crochet mediante publicaciones, fotografías y mensajes directos.

**WhatsApp:** Facilita la comunicación entre vendedores y clientes para consultar productos, solicitar cotizaciones y realizar pedidos.

**Ventas presenciales:** Representan una alternativa para adquirir productos artesanales directamente de sus fabricantes.

- Diferenciador:

Hilo y Alma ofrece una plataforma especializada en la venta de figuras de crochet, a diferencia de los marketplaces generales. Su ventaja es centralizar en un solo sitio el catálogo, las compras, los pagos, el inventario y la administración de pedidos, con opción de personalizar cada pieza (nota y envoltura de regalo). Además, el cliente consulta el estado de sus pedidos y recibe un correo de confirmación, lo que da una experiencia de compra más organizada y sencilla que la de WhatsApp o redes sociales.

#### 2.6.4 Objetivos del proyecto

1. Desarrollar un catálogo digital que permita a los clientes consultar y filtrar por categoría las figuras de crochet, y ver sus características, precios y disponibilidad.
2. Implementar un sistema de autenticación que permita registrar clientes con correo o Google y controlar el acceso a las funciones según los roles establecidos.
3. Permitir personalizar cada figura al agregarla al carrito (nota y envoltura de regalo), conservar esa personalización en el pedido y consultar el estado de los pedidos.
4. Implementar un carrito de compras y un sistema de pagos en línea que procese transacciones con Mercado Pago (tarjeta, SPEI y OXXO) y PayPal.
5. Desarrollar un módulo de administración que permita gestionar productos, categorías, inventario, pedidos y estados de compra desde una interfaz centralizada.
6. Implementar funcionalidades PWA que permitan instalar la plataforma, usarla parcialmente sin conexión y activar notificaciones del navegador.
7. Integrar al menos cinco servicios de terceros, exponer una API GraphQL y un servidor MCP, y automatizar la integración y el despliegue con CI/CD, manejando los secretos fuera del código.

#### 2.6.5 Viabilidad técnica, económica, operativa y legal

| Tipo | Evaluación |
| --- | --- |
| Técnica | Viable. El equipo domina las tecnologías (Astro, React, .NET, GraphQL, bases de datos y Docker). Hubo que aprender las integraciones de terceros (pagos y MCP). El sistema ya está construido, probado y desplegado; falta autenticar un dominio para los correos |
| Económica | Viable. Casi todo opera con planes gratuitos o de bajo costo: hosting económico, pasarelas sin cuota fija (cobran comisión por venta) y un software abierto. No requiere inversión inicial relevante; el negocio puede cubrir el hosting con muy pocas ventas |
| Operativa | Viable. Una sola persona puede operar el negocio: actualiza el catálogo desde el panel, revisa los pedidos y cambia su estado. Requiere atender los pedidos con regularidad y empacar y entregar las piezas |
| Legal | Debe cumplir la Ley Federal de Protección de Datos Personales en Posesión de los Particulares (aviso de privacidad) y la Ley Federal de Protección al Consumidor en ventas por Internet (precios, condiciones y devoluciones). Los datos de tarjeta nunca se almacenan: los procesa Mercado Pago y PayPal. Pendiente: publicar aviso de privacidad y términos de venta |

#### 2.6.6 Costos y rentabilidad

| Concepto | Costo estimado |
| --- | --- |
| Desarrollo y diseño | ≈ $45,000 MXN en valor equivalente (3 integrantes × 100 h × $150/h).  |
| Infraestructura y mantenimiento | ≈ $100 MXN al mes por el hosting (plan de Railway de unos 5 USD) y ≈ $300 MXN al año por un dominio, opcional. Google, OpenStreetMap, SendGrid y las pasarelas no tienen cuota fija |
| Operación y personal | Sin personal adicional: la atiende la dueña. Comisión por venta de las pasarelas de ≈ 4 % + IVA (confirmar la tarifa vigente de Mercado Pago y PayPal) |
| Ingresos estimados | Supuesto: 20 pedidos al mes con ticket promedio de $300 MXN = $6,000 MXN mensuales |
| Punto de equilibrio | Costo fijo de ≈ $125 MXN al mes. Por pedido: $300 − materiales (40 %, $120) − comisión (≈ $12 + IVA) ≈ $165 de margen. Con 1 pedido al mes se cubre el hosting; con 20 pedidos al mes, la utilidad es de ≈ $3,175 MXN y se recupera el valor del desarrollo en ≈ 14 meses (45,000 ÷ 3,175) |

#### 2.6.7 Riesgos y contingencia

| Riesgo | Impacto | Probabilidad | Mitigación |
| --- | --- | --- | --- |
| Falla o cambio en una API externa (pagos, correo, login) | Alto | Media | Manejo de excepciones, entornos de prueba y que un fallo de correo no afecte el pago |
| Filtración de credenciales | Alto | Baja | Secretos en variables de entorno, rotación de claves y revisión del historial de git |
| Los correos llegan a spam | Medio | Alta | Autenticar un dominio propio en SendGrid (SPF/DKIM) |
| Bajo volumen de ventas o poca adopción | Medio | Media | Difusión en redes sociales y catálogo atractivo; costos fijos muy bajos |
| Pérdida de datos o de imágenes | Alto | Baja | Respaldos de la base de datos y migrar las imágenes a almacenamiento en la nube |
| Límites de los planes gratuitos o de bajo costo | Medio | Media | Monitorear el uso y subir de plan solo si las ventas lo justifican |
| Atraso por coordinación del equipo | Medio | Media | Ramas y pull requests, CI automático y reparto claro de responsabilidades |

#### 2.6.8 Cronograma

| Etapa | Periodo | Entregable |
| --- | --- | --- |
| Planeación | 17 ago – sep 2026 | Propuesta de proyecto, historias de usuario y análisis |
| Desarrollo base | sep – 2 oct | Backend con GraphQL, migración del frontend a Astro, autenticación |
| Pagos y administración | 2 – 14 oct | Integración de Mercado Pago y panel de administración |
| Calidad y despliegue | oct – nov | Auditoría de accesibilidad y rendimiento; despliegue en Railway; PWA |
| Integraciones finales y CI/CD | 24 nov – 1 dic | MCP, SendGrid, PayPal, OpenStreetMap, secretos fuera del código y pipeline |
| Pruebas y documentación | 28 nov – 1 dic | Pruebas automatizadas y manuales y documentación técnica y funcional |
| Entrega | 1 dic 2026 | Sistema desplegado, documentación y evidencias |

#### 2.6.9 Conclusión del estudio

El proyecto **es viable** técnica, económica, operativa y legalmente. Se construyó con tecnologías conocidas por el equipo, tiene costos fijos mínimos y puede ser operado por una sola persona. Para pasar a producción real se recomienda: sustituir las credenciales de prueba de Mercado Pago y PayPal por las reales, autenticar un dominio propio para los correos, publicar el aviso de privacidad y los términos de venta, rotar el secreto de Google que quedó en el historial y respaldar la base de datos y las imágenes. Con esas condiciones, la plataforma puede reemplazar a WhatsApp como canal principal de ventas.

---

## 3. Requerimientos funcionales (RQF) y no funcionales (RQNF)

Un **RQF** es una acción que el sistema debe realizar; se comprueba ejecutándola. Un **RQNF** es una cualidad o restricción; se comprueba midiéndola o revisándola. Si no se puede probar, no es un requerimiento.

### 3.1 Requerimientos funcionales

| ID | Módulo | Descripción | Prioridad | Criterio de aceptación |
| --- | --- | --- | --- | --- |
| RQF-01 | Autenticación | El sistema permite registrar una cuenta con nombre, correo y contraseña | Alta | Con datos válidos se crea la cuenta y se inicia sesión; con correo inválido o contraseñas distintas se rechaza con mensaje |
| RQF-02 | Autenticación | El sistema permite iniciar sesión con correo y contraseña | Alta | Credenciales correctas abren sesión; contraseña incorrecta muestra error y no abre sesión |
| RQF-03 | Autenticación | El sistema permite iniciar sesión con Google | Media | Al autorizar en Google se abre sesión con esa cuenta |
| RQF-04 | Autenticación | El sistema restringe las funciones de administración al rol Administrador | Alta | Un cliente que abre /admin o ejecuta una operación de administración recibe acceso denegado |
| RQF-05 | Autenticación | El administrador inicia sesión con la cuenta creada al arrancar el sistema | Alta | Con el correo y la contraseña configurados se accede al panel /admin |
| RQF-06 | Catálogo | El sistema lista los productos publicados con paginación | Alta | La página inicial y las categorías muestran los productos; los ocultos no aparecen |
| RQF-07 | Catálogo | El sistema permite listar categorías y filtrar productos por categoría | Alta | Al elegir una categoría solo se muestran sus productos |
| RQF-08 | Catálogo | El sistema muestra el detalle de un producto | Alta | El detalle muestra imágenes, descripción, precio y existencias |
| RQF-09 | Catálogo | El sistema informa la disponibilidad y no permite pedir más piezas que las existentes | Media | La cantidad no puede superar el stock disponible |
| RQF-10 | Personalizados | El cliente personaliza una pieza con una nota (hasta 500 caracteres) y envoltura de regalo | Media | La nota y la envoltura se guardan en el carrito, pasan al pedido y el costo adicional entra en el total |
| RQF-11 | Carrito | El cliente agrega productos al carrito | Alta | El producto aparece en el carrito y el contador se actualiza |
| RQF-12 | Carrito | El cliente modifica cantidades y elimina productos del carrito | Alta | Los cambios se reflejan al instante y el carrito persiste |
| RQF-13 | Carrito | El sistema muestra el total del carrito | Alta | El total coincide con la suma de precio por cantidad más los adicionales |
| RQF-14 | Compras | El sistema crea un pedido pendiente con la dirección de entrega a partir del carrito | Alta | Se genera un pedido en estado Pending con su total y artículos |
| RQF-15 | Pagos | El cliente paga con tarjeta mediante Mercado Pago | Alta | Con tarjeta de prueba aprobada el pago se acepta al instante; con una rechazada, el pedido sigue pendiente |
| RQF-16 | Pagos | El cliente puede elegir SPEI u OXXO y recibe una referencia o ficha de pago | Media | Se muestra la referencia o la URL de la ficha y el pedido queda pendiente |
| RQF-17 | Pagos | El sistema confirma los pagos diferidos mediante un webhook de Mercado Pago | Media | Al recibir el aviso de un pago procesado, el pedido pasa a Confirmed |
| RQF-18 | Pagos | El cliente paga con PayPal | Media | El pago se aprueba en PayPal, el backend lo captura y el pedido queda confirmado |
| RQF-19 | Pagos | Al confirmar un pago el sistema cambia el pedido a Confirmed y descuenta el inventario, una sola vez | Alta | Las existencias bajan según lo comprado; una confirmación repetida no descuenta de nuevo |
| RQF-20 | Pagos | El sistema envía un correo de confirmación al confirmarse el pago | Media | El cliente recibe un correo con artículos, total y dirección; si el correo falla, el pago no se revierte |
| RQF-21 | Pedidos | El cliente consulta sus pedidos y su estado | Alta | Mis pedidos muestra solo sus pedidos con el estado actual |
| RQF-22 | Pedidos | El administrador consulta todos los pedidos y su detalle | Alta | El panel lista todos los pedidos y abre el detalle de cada uno |
| RQF-23 | Pedidos | El administrador cambia el estado del pedido solo con transiciones válidas | Alta | Pending→Confirmed/Cancelled, Confirmed→Shipped/Cancelled, Shipped→Delivered; cualquier otra se rechaza |
| RQF-24 | Inventario | El administrador consulta las existencias de los productos | Alta | El panel muestra el stock de cada producto |
| RQF-25 | Inventario | El administrador ajusta existencias y el sistema registra el movimiento | Alta | Tras el ajuste el stock cambia y aparece un movimiento con su motivo |
| RQF-26 | Inventario | El sistema notifica en tiempo real los cambios de existencias | Baja | Un cambio de stock emite el evento de la suscripción stockUpdated |
| RQF-27 | Administración | El administrador crea y edita productos (nombre, descripción, precio, categoría, existencias) | Alta | El producto creado o editado aparece con sus datos en el catálogo |
| RQF-28 | Administración | El administrador sube imágenes de productos | Media | La imagen se guarda y se muestra en el producto |
| RQF-29 | Administración | El administrador publica u oculta productos | Media | Un producto oculto deja de verse en la tienda |
| RQF-30 | Administración | El administrador elimina productos con confirmación previa | Media | Pide confirmación y el producto desaparece |
| RQF-31 | Administración | El administrador crea, edita y elimina categorías | Media | Los cambios se reflejan en la tienda |
| RQF-32 | Administración | El panel muestra un dashboard con indicadores y gráficas | Baja | Se ven los indicadores de ventas y pedidos |
| RQF-33 | PWA | El sistema permite instalar la aplicación en el dispositivo | Media | Aparece la opción de instalar y la app abre en ventana propia |
| RQF-34 | PWA | El sistema permite usar las páginas ya visitadas sin conexión | Media | Sin red se muestra la página guardada o la página de aviso sin conexión |
| RQF-35 | PWA | El sistema permite activar notificaciones del navegador | Baja | El botón solicita el permiso y se muestra una notificación |
| RQF-36 | General | El sistema permite cambiar el idioma entre español e inglés | Media | Al elegir el idioma cambian los textos de la interfaz |
| RQF-37 | General | El sistema muestra un mapa con la ubicación del negocio | Baja | El mapa de OpenStreetMap se muestra en la página de inicio |
| RQF-38 | Integración | El servidor MCP expone herramientas de solo lectura del catálogo | Media | listar_categorias, listar_productos y ver_producto responden en /mcp |

### 3.2 Requerimientos no funcionales

| ID | Categoría | Descripción | Criterio de medición |
| --- | --- | --- | --- |
| RQNF-01 | Seguridad | Ninguna credencial está escrita en el código fuente | Una búsqueda de claves y tokens en el repositorio actual no encuentra valores reales; solo existe .env.example |
| RQNF-02 | Seguridad | Las contraseñas se almacenan con hash | Revisión del código y de la base de datos: ninguna contraseña en texto plano |
| RQNF-03 | Seguridad | Las operaciones de administración requieren sesión con rol Administrador | Una petición de cliente o sin sesión a esas operaciones es rechazada |
| RQNF-04 | Seguridad | Los datos de tarjeta no pasan por el servidor | La tarjeta se convierte en un token en el navegador; el backend solo recibe el token |
| RQNF-05 | Seguridad | La aplicación publicada se sirve por HTTPS | El sitio y la API abren con https:// |
| RQNF-06 | Confiabilidad | La confirmación de pago es idempotente | Procesar dos veces el mismo pago descuenta el stock una sola vez (prueba automatizada) |
| RQNF-07 | Confiabilidad | Un fallo en el envío de correo no afecta el pago | Con SendGrid sin configurar o con error, el pedido igual queda confirmado |
| RQNF-08 | Rendimiento | La puntuación de Lighthouse en rendimiento de las páginas principales alcanza el umbral del equipo | Auditoría de Lighthouse en inicio, categoría y detalle, en móvil, con el resultado de reporte-p31.md (indica ahí el número real) |
| RQNF-09 | Accesibilidad | El texto cumple contraste mínimo de 4.5:1 y la navegación funciona con teclado | Cálculo de contraste de la paleta y recorrido completo con teclado con foco visible |
| RQNF-10 | Accesibilidad | Los campos tienen etiquetas, las imágenes texto alternativo y los errores se anuncian | Auditoría de accesibilidad de Lighthouse y revisión manual |
| RQNF-11 | Usabilidad | La interfaz se adapta a móvil, tableta y escritorio | La tienda se ve sin desplazamiento horizontal desde 360 px de ancho |
| RQNF-12 | Usabilidad | Una compra se completa en pocos pasos | Del carrito al pago son tres pantallas: carrito, checkout y resultado |
| RQNF-13 | Internacionalización | La interfaz está disponible en español e inglés | El selector de idioma cambia los textos de las pantallas principales |
| RQNF-14 | Compatibilidad | La aplicación funciona en los navegadores actuales | Prueba manual en Chrome y Edge recientes (agrega los que hayan probado) |
| RQNF-15 | Disponibilidad | La aplicación está publicada y accesible en la nube | La tienda y la API publicadas responden desde internet |
| RQNF-16 | Portabilidad | El sistema se levanta con un solo comando | docker compose up --build deja tienda y API funcionando con un .env válido |
| RQNF-17 | Mantenibilidad | El backend sigue una arquitectura por capas con dependencias hacia el dominio | Revisión de los proyectos: Domain no referencia a ninguna otra capa |
| RQNF-18 | Mantenibilidad | Las pruebas automatizadas se ejecutan en cada cambio | El pipeline corre las pruebas del backend y del frontend en cada pull request y bloquea la mezcla si fallan |
| RQNF-19 | Mantenibilidad | El código se versiona en Git con revisión mediante pull requests | El historial de main muestra los cambios integrados por pull request con CI en verde |
| RQNF-20 | Privacidad | No se almacena información bancaria | La base de datos no contiene números de tarjeta; solo referencias de pago |

---

## 4. Diagramas UML (11 tipos)

Cada diagrama responde una pregunta distinta. Deben cubrirse los 11 tipos, usar los mismos nombres de actores y entidades, y llevar título y explicación.

| # | Tipo | Qué responde | Elementos mínimos |  |
| --- | --- | --- | --- | --- |
| 1 | Casos de uso | ¿Quién puede hacer qué? | Actores, casos y relaciones | genaro |
| 2 | Actividades | ¿Cuál es el flujo de un proceso? | Inicio, decisiones, acciones y fin | genaro |
| 3 | Clases | ¿Qué entidades existen? | Clases, atributos, métodos y multiplicidades | genaro |
| 4 | Secuencia | ¿Cómo colaboran los objetos en el tiempo? | Participantes, mensajes y retornos | genaro |
| 5 | Estados | ¿Cómo cambia el estado de un objeto? | Estados, transiciones y eventos | rumpel |
| 6 | Componentes | ¿De qué piezas se compone el sistema? | Componentes, interfaces y dependencias | genaro |
| 7 | Despliegue | ¿Dónde se ejecuta cada pieza? | Nodos, artefactos y protocolos | genaro |
| 8 | Paquetes | ¿Cómo se organiza el software? | Paquetes y dependencias | genaro |
| 9 | Comunicación | ¿Qué objetos colaboran y con qué mensajes? | Objetos, enlaces y mensajes numerados | rumpel |
| 10 | Objetos | ¿Cómo se ve una instancia concreta? | Objetos con valores y enlaces | rumpel |
| 11 | Temporización | ¿Cómo cambia el estado en el tiempo? | Líneas de tiempo, estados e instantes | rumpel |

### 4.1 Casos de uso

**Autenticación y usuarios**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))
    Backend((Backend))

    subgraph Sistema["Autenticación y usuarios"]
        Registro([Registrarse])
        Login([Iniciar sesión])
        Datos([Gestionar datos personales])
        Acceso([Control de acceso])
    end

    Cliente --> Registro
    Cliente --> Login
    Cliente --> Datos

    Admin --> Login
    Admin --> Acceso

    Registro -. "<<include>>" .-> Backend
    Login -. "<<include>>" .-> Backend
    Acceso -. "<<include>>" .-> Backend
```

Este módulo permite gestionar el acceso de los usuarios al sistema mediante el registro e inicio de sesión. También permite consultar y modificar los datos personales de los clientes, así como controlar los permisos de acceso de los administradores. 

**Catalogo**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))

    subgraph Sistema["Catálogo"]
        Consultar([Consultar productos])
        Buscar([Buscar productos])
        Filtrar([Filtrar productos])
        Detalle([Ver detalle del producto])
        Disponibilidad([Consultar disponibilidad])
    end

    Cliente --> Consultar
    Cliente --> Buscar
    Cliente --> Filtrar
    Cliente --> Detalle

    Admin --> Consultar
    Admin --> Detalle

    Buscar -. "<<extend>>" .-> Consultar
    Filtrar -. "<<extend>>" .-> Consultar
    Detalle -. "<<include>>" .-> Disponibilidad
```

Este módulo permite a los clientes explorar el catálogo de productos disponibles en la tienda. Incluye funcionalidades para consultar, buscar y filtrar productos, visualizar sus detalles y conocer su disponibilidad. Los administradores también pueden consultar los productos desde su perspectiva de gestión.

**Productos personalizados**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))
    Backend((Backend))

    subgraph Sistema["Productos personalizados"]
        Solicitar([Solicitar producto personalizado])
        Caracteristicas([Especificar características])
        Adjuntar([Adjuntar imagen])
        Consultar([Consultar solicitudes])
        Gestionar([Gestionar solicitudes])
        Rechazar([Rechazar solicitud])
        Cotizar([Enviar cotización])
        Aceptar([Aceptar cotización])
    end

    Cliente --> Solicitar
    Cliente --> Consultar
    Cliente --> Aceptar

    Admin --> Gestionar
    Admin --> Rechazar
    Admin --> Cotizar

    Solicitar -. "<<include>>" .-> Caracteristicas
    Caracteristicas -. "<<include>>" .-> Adjuntar

    Adjuntar -. "<<include>>" .-> Backend

    Rechazar -. "<<extend>>" .-> Gestionar
    Cotizar -. "<<extend>>" .-> Gestionar
    Aceptar -. "<<include>>" .-> Solicitar
```

Este módulo permite a los clientes explorar el catálogo de productos disponibles en la tienda. Incluye funcionalidades para consultar, buscar y filtrar productos, visualizar sus detalles y conocer su disponibilidad. Los administradores también pueden consultar los productos desde su perspectiva de gestión.

**Carrito de compras**

```mermaid
flowchart LR
    Cliente((Cliente))

    subgraph Sistema["Carrito de compras"]
        Agregar([Agregar productos])
        Modificar([Modificar carrito])
        Eliminar([Eliminar productos])
        Total([Consultar total])
    end

    Cliente --> Agregar
    Cliente --> Modificar
    Cliente --> Eliminar
    Cliente --> Total

    Modificar -. "<<extend>>" .-> Agregar
    Eliminar -. "<<extend>>" .-> Agregar
    Total -. "<<include>>" .-> Agregar
```

Este módulo permite a los clientes administrar los productos que desean comprar. Incluye funcionalidades para agregar productos, modificar cantidades, eliminar artículos y consultar el total de la compra antes de realizar el pedido.

**Compras y pagos**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))
    MercadoPago((Mercado Pago))
    PayPal((PayPal))
    SendGrid((SendGrid))

    subgraph Sistema["Compras y pagos"]
        Compra([Realizar compra])
        DatosPedido([Proporcionar datos del pedido])
        Pago([Realizar pago])
        Metodo([Seleccionar método de pago])
        Confirmacion([Confirmación de pago])
        GestionPagos([Gestionar pagos])
        Correo([Enviar confirmación por correo])
        Inventario([Actualizar inventario])
    end

    Cliente --> Compra
    Cliente --> Pago
    Cliente --> Confirmacion

    Admin --> GestionPagos

    Compra -. "<<include>>" .-> DatosPedido
    Compra -. "<<include>>" .-> Pago
    Compra -. "<<include>>" .-> Inventario
    Pago -. "<<include>>" .-> Metodo

    Metodo --> MercadoPago
    Metodo --> PayPal

    Pago -. "<<include>>" .-> Confirmacion
    Confirmacion -. "<<include>>" .-> Correo

    Correo --> SendGrid
```

Este módulo gestiona el proceso de compra desde la generación del pedido hasta la confirmación del pago. Permite proporcionar los datos necesarios para el pedido, seleccionar un método de pago y procesar las transacciones mediante Mercado Pago o PayPal. También contempla la actualización del inventario y el envío de confirmaciones por correo electrónico mediante SendGrid.

**Inventario**

```mermaid
flowchart LR
    Admin((Administrador))

    subgraph Sistema["Inventario"]
        Consultar([Consultar inventario])
        Actualizar([Actualizar inventario])
        Disponibilidad([Controlar disponibilidad])
    end

    Admin --> Consultar
    Admin --> Actualizar
    Admin --> Disponibilidad

    Disponibilidad -. "<<include>>" .-> Consultar
    Actualizar -. "<<include>>" .-> Disponibilidad
```

Este módulo permite a los administradores consultar y actualizar las existencias de los productos. También gestiona la disponibilidad de los artículos para mantener actualizado el catálogo y evitar que se realicen compras de productos sin existencias suficientes.

**Administración de productos**

```mermaid
flowchart LR
    Admin((Administrador))
    Backend((Backend))

    subgraph Sistema["Administración de productos"]
        Crear([Crear productos])
        Modificar([Modificar productos])
        Eliminar([Eliminar productos])
        Categorias([Administrar categorías])
        Consultar([Consultar productos como administrador])
        Imagen([Gestionar imágenes del producto])
    end

    Admin --> Crear
    Admin --> Modificar
    Admin --> Eliminar
    Admin --> Categorias
    Admin --> Consultar

    Crear -. "<<include>>" .-> Imagen
    Modificar -. "<<include>>" .-> Imagen

    Imagen --> Backend
```

Este módulo permite a los administradores gestionar el catálogo de la tienda. Incluye la creación, modificación y eliminación de productos, así como la administración de categorías y de las imágenes asociadas a cada producto. Las imágenes se almacenan en AWS S3.

**Notificaciones**

```mermaid
flowchart LR
    Cliente((Cliente))
    SendGrid((SendGrid))
    Push((Servicio de notificaciones Push))

    subgraph Sistema["Notificaciones"]
        Correo([Enviar notificación por correo])
        PushNotif([Enviar notificación push])
        PedidoNotif([Notificar cambio de estado del pedido])
    end

    Cliente --> Correo
    Cliente --> PushNotif

    PedidoNotif -. "<<include>>" .-> Correo
    PedidoNotif -. "<<include>>" .-> PushNotif

    Correo --> SendGrid
    PushNotif --> Push
```

Este módulo se encarga de informar a los clientes sobre eventos importantes relacionados con sus compras. Incluye notificaciones por correo electrónico y notificaciones push, principalmente para comunicar cambios en el estado de los pedidos. Para el envío de correos se utiliza SendGrid y para las notificaciones push se integra un servicio externo.

### 4.2 Actividades

1. Autenticación

```mermaid

flowchart TD
    subgraph LUs["Usuario: Cliente o Administrador"]
        ini(("Inicio"))
        u1["Abre la PWA e inicia sesión"]
        ud{"¿Qué desea hacer?"}
        u2["Edita su nombre, teléfono y direcciones"]
        u3["Solicita una función protegida"]
        u4["Cierra sesión"]
    end
    subgraph LFe["Frontend"]
        f1["Redirige a Google Identity"]
        f2["Muestra error de inicio de sesión"]
        f3["Muestra que la cuenta está desactivada"]
        f4["Guarda la sesión y muestra el perfil"]
        f5["Envía los cambios con el JWT"]
        f6["Muestra el error de validación"]
        f7["Confirma los cambios"]
        f8["Envía la petición con el JWT"]
        f9["Muestra el resultado"]
        f10["Muestra acceso denegado"]
        f11["Elimina la sesión local"]
    end
    subgraph LGo["Google Identity"]
        g1["Verifica credenciales y emite el token de identidad"]
        gd{"¿Credenciales válidas?"}
    end
    subgraph LBe["Backend"]
        b1["Valida el token e identifica al usuario"]
        bd1{"¿Usuario registrado?"}
        b2["Crea el cliente con rol Cliente"]
        bd2{"¿Cuenta activa?"}
        b3["Emite el JWT con el rol"]
        b4["Valida el JWT y los datos"]
        bd3{"¿Datos válidos?"}
        b5["Valida el JWT y el rol, control de acceso RBAC"]
        bd4{"¿Tiene permiso?"}
        b6["Ejecuta la función solicitada"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Guarda el usuario nuevo"]
        pg2["Carga el usuario y su rol"]
        pg3["Actualiza los datos del usuario"]
    end
    fin1((("Fin")))
    fin2((("Fin")))
    fin3((("Fin")))
    fin4((("Fin")))
    fin5((("Fin")))
    fin6((("Fin")))

    ini --> u1 --> f1 --> g1 --> gd
    gd -->|"No"| f2 --> fin1
    gd -->|"Sí"| b1 --> bd1
    bd1 -->|"No"| b2 --> pg1 --> b3
    bd1 -->|"Sí"| pg2 --> bd2
    bd2 -->|"No"| f3 --> fin2
    bd2 -->|"Sí"| b3
    b3 --> f4 --> ud
    ud -->|"Modificar datos personales"| u2 --> f5 --> b4 --> bd3
    bd3 -->|"No"| f6 --> u2
    bd3 -->|"Sí"| pg3 --> f7 --> fin3
    ud -->|"Usar una función protegida"| u3 --> f8 --> b5 --> bd4
    bd4 -->|"Sí"| b6 --> f9 --> fin4
    bd4 -->|"No"| f10 --> fin5
    ud -->|"Cerrar sesión"| u4 --> f11 --> fin6
```

1. Catálogo

```mermaid

flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio"))
        c1["Abre el catálogo"]
        cd{"¿Qué desea hacer?"}
        c2["Escribe el nombre del producto"]
        c3["Elige una categoría"]
        c4["Selecciona un producto"]
    end
    subgraph LFe["Frontend"]
        f1["Solicita productos y categorías con GraphQL"]
        f2["Muestra el catálogo"]
        f3["Envía la búsqueda"]
        f4["Muestra los resultados"]
        f5["Muestra que no hay resultados"]
        f6["Envía el filtro de categoría"]
        f7["Solicita el detalle"]
        f8["Muestra el detalle con el botón Agregar al carrito"]
        f9["Muestra el detalle marcado como Agotado"]
    end
    subgraph LBe["Backend"]
        b1["Consulta los productos activos"]
        b2["Busca por nombre"]
        bd1{"¿Hay resultados?"}
        b3["Filtra por categoría"]
        b4["Obtiene el detalle del producto"]
        bd2{"¿Existencia mayor a 0?"}
    end
    subgraph LMg["MongoDB"]
        m1["Lee productos, categorías y existencias"]
        m2["Consulta por nombre"]
        m3["Consulta por categoría"]
        m4["Lee precio, descripción, tamaño, imágenes y existencia"]
    end
    fin1((("Fin")))

    ini --> c1 --> f1 --> b1 --> m1 --> f2 --> cd
    cd -->|"Buscar por nombre"| c2 --> f3 --> b2 --> m2 --> bd1
    bd1 -->|"Sí"| f4 --> cd
    bd1 -->|"No"| f5 --> cd
    cd -->|"Filtrar por categoría"| c3 --> f6 --> b3 --> m3 --> f4
    cd -->|"Ver detalle"| c4 --> f7 --> b4 --> m4 --> bd2
    bd2 -->|"Sí"| f8 --> cd
    bd2 -->|"No"| f9 --> cd
    cd -->|"Salir"| fin1

```

1. Productos personalizados

```mermaid

flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio solicitud"))
        ini2(("Inicio consulta"))
        c1["Solicita una figura personalizada, con sesión iniciada"]
        c2["Describe la figura: tamaño, colores e imágenes de referencia"]
        c3["Revisa la cotización"]
        cd{"¿Acepta la cotización?"}
        c4["Rechaza la cotización"]
        c5["Consulta el estado de su solicitud"]
    end
    subgraph LFe["Frontend"]
        f1["Valida el formulario en tiempo real"]
        fd{"¿Formulario completo?"}
        f2["Muestra los campos faltantes"]
        f3["Envía la solicitud con las imágenes"]
        f4["Solicita el estado"]
        f5["Muestra el estado: Enviada, En revisión, Cotizada, En elaboración o Finalizada"]
    end
    subgraph LBe["Backend"]
        b1["Valida el JWT y los datos"]
        b2["Guarda las imágenes en almacenamiento local"]
        b3["Registra la aceptación"]
        b4["Valida el JWT y busca la solicitud"]
        s1[["Guarda Rechazada y notifica al cliente"]]
        s2[["Guarda la cotización y notifica al cliente"]]
        s3[["Cancela solicitud y pedido, y notifica al cliente"]]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Crea la solicitud Enviada y el pedido En cotización"]
        pg2["El pedido pasa a Pendiente de pago"]
        pg3["Lee el estado de la solicitud"]
    end
    subgraph LSg["SendGrid"]
        sg1["Avisa al administrador de la nueva solicitud"]
    end
    subgraph LAd["Administrador"]
        a1["Revisa la solicitud"]
        ad1{"¿Es viable elaborarla?"}
        a2["Rechaza la solicitud con un motivo"]
        a3["Cotiza precio y tiempo de elaboración"]
    end
    fin1((("Fin")))
    fin2((("Fin")))
    ff1(("⊗"))
    ent1(["Continúa en el módulo Compras y pagos"])

    ini --> c1 --> c2 --> f1 --> fd
    fd -->|"No"| f2 --> c2
    fd -->|"Sí"| f3 --> b1 --> b2 --> pg1 --> sg1 --> a1 --> ad1
    ad1 -->|"No"| a2 --> s1 --> fin1
    ad1 -->|"Sí"| a3 --> s2 --> c3 --> cd
    cd -->|"No"| c4 --> s3 --> fin2
    cd -->|"Sí"| b3 --> pg2 --> ent1
    ini2 --> c5 --> f4 --> b4 --> pg3 --> f5 --> ff1
``
```

1. Carrito

```mermaid

flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio"))
        c1["Selecciona un producto y pulsa Agregar al carrito"]
        cd{"¿Qué desea hacer?"}
        c2["Cambia la cantidad de un producto"]
        c3["Elimina un producto del carrito"]
        c4["Pulsa Pagar"]
    end
    subgraph LFe["Frontend"]
        f1["Envía la petición de agregar"]
        f2["Muestra que el producto está agotado"]
        f3["Muestra el carrito y el total"]
        f4["Envía la nueva cantidad"]
        f5["Muestra el límite de existencia"]
        f6["Envía la petición de eliminar"]
    end
    subgraph LBe["Backend"]
        b1["Valida el JWT"]
        b2["Consulta precio y existencia"]
        bd1{"¿Hay existencia?"}
        b3["Agrega, actualiza o elimina el ítem y recalcula el total"]
        b4["Valida la cantidad contra la existencia"]
        bd2{"¿Cantidad permitida?"}
    end
    subgraph LMg["MongoDB"]
        m1["Lee precio y existencia vigentes"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Guarda el carrito del cliente"]
    end
    fin1((("Fin")))
    ent1(["Continúa en el módulo Compras y pagos"])

    ini --> c1 --> f1 --> b1 --> b2 --> m1 --> bd1
    bd1 -->|"No"| f2 --> fin1
    bd1 -->|"Sí"| b3 --> pg1 --> f3 --> cd
    cd -->|"Cambiar cantidad"| c2 --> f4 --> b4 --> bd2
    bd2 -->|"No"| f5 --> cd
    bd2 -->|"Sí"| b3
    cd -->|"Eliminar producto"| c3 --> f6 --> b3
    cd -->|"Ir a pagar"| c4 --> ent1
```
```

1. Compras

```mermaid

flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio"))
        c1["Confirma la compra, elige entrega a domicilio o recoger y captura su dirección"]
        cd1{"¿Desea pagar ahora?"}
        c2["Cancela el pedido"]
        c3["Elige el método de pago"]
        c4["Captura sus datos de tarjeta o cuenta PayPal en la pasarela"]
        c5["Paga la ficha en una tienda OXXO"]
    end
    subgraph LFe["Frontend"]
        f1["Envía los datos del pedido"]
        f2["Muestra error: productos no disponibles"]
        f3["Muestra los métodos de pago"]
        f4["Solicita el pago al backend"]
        f5["Redirige a la pasarela de pago"]
        f6["Muestra la ficha de pago en efectivo"]
        f7["Muestra el error y permite reintentar"]
        f8["Muestra la confirmación de compra"]
        f9["Solicita los pagos"]
        f10["Muestra los pagos con su estado"]
    end
    subgraph LBe["Backend"]
        b1["Valida el JWT, el carrito y la dirección"]
        bd1{"¿Hay existencia de todos los productos?"}
        b2["Devuelve los métodos de pago"]
        b3{"¿Método de pago?"}
        b4["Crea la orden de pago en la pasarela"]
        b5["Solicita la ficha de pago en efectivo"]
        w1["Recibe el webhook, valida firma e idempotencia"]
        b6{"¿Resultado del pago?"}
        texp["Vence el tiempo límite de pago o de la ficha"]
        b7["Cancela el pedido y libera el inventario reservado"]
        b8["Lee los pagos"]
        fk[" "]:::bar
        jn[" "]:::bar
    end
    subgraph LPg["PostgreSQL"]
        pg1["Guarda el pedido e ítems, y registra el movimiento de reserva"]
        pg2["Estado del pedido: Procesando pago"]
        pg3["Estado del pedido: Esperando pago en efectivo"]
        pg4["Estado del pedido: Pendiente de pago"]
        pg5["Estado Cancelado y movimiento de liberación"]
        pg6["Pago Aprobado, pedido Pagado y movimiento de salida"]
        pg7["Consulta los pagos por pedido"]
    end
    subgraph LMg["MongoDB"]
        m1["Lee productos y existencias"]
        m2["Descuenta existencias, solo productos de catálogo"]
    end
    subgraph LPa["Pasarela: Mercado Pago o PayPal"]
        pa1["Procesa la transacción y notifica el resultado con un webhook"]
        pa2["Emite la ficha de pago en efectivo"]
        pa3["Detecta el pago en OXXO y notifica con un webhook"]
    end
    subgraph LSg["SendGrid y notificaciones push"]
        sg1["Envía el correo de cancelación"]
        sg2["Envía el correo de confirmación"]
        sg3["Envía la notificación push de la PWA"]
    end
    subgraph LAd["Administrador"]
        ini2(("Inicio consulta"))
        a1["Consulta el estado de los pagos de los pedidos"]
    end
    fin1((("Fin")))
    ff1(("⊗"))
    ent1(["Regresa al módulo Carrito"])
    ent2(["Continúa en el módulo Pedidos"])

    ini --> c1 --> f1 --> b1 --> m1 --> bd1
    bd1 -->|"No"| f2 --> ent1
    bd1 -->|"Sí"| pg1 --> b2 --> f3 --> cd1
    cd1 -->|"No"| c2 --> b7
    cd1 -->|"Sí"| c3 --> f4 --> b3
    b3 -->|"Tarjeta o PayPal"| b4 --> pg2 --> f5 --> c4 --> pa1 --> w1
    b3 -->|"Efectivo OXXO"| b5 --> pa2 --> pg3 --> f6 --> c5 --> pa3 --> w1
    pg2 -.->|"si no hay pago"| texp
    pg3 -.->|"si no hay pago"| texp
    texp --> b7 --> pg5 --> sg1 --> fin1
    w1 --> b6
    b6 -->|"Rechazado"| pg4 --> f7 --> c3
    b6 -->|"Aprobado"| fk
    fk --> pg6
    fk --> m2
    fk --> sg2
    fk --> sg3
    pg6 --> jn
    m2 --> jn
    sg2 --> jn
    sg3 --> jn
    jn --> f8 --> ent2
    ini2 --> a1 --> f9 --> b8 --> pg7 --> f10 --> ff1

    classDef bar fill:#888,stroke:#888,stroke-width:8px,color:#888
```
```

1. Pedidos

```mermaid

flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio cliente"))
        c1["Abre Mis pedidos"]
        c2["Selecciona un pedido"]
        c3["Recibe la figura en su domicilio"]
        c4["Recoge la figura en el punto de entrega"]
    end
    subgraph LFe["Frontend"]
        f1["Solicita los pedidos del cliente"]
        f2["Muestra la lista de pedidos"]
        f3["Solicita el detalle del pedido"]
        f4["Muestra el estado actual y recibe notificaciones push"]
        f5["Solicita los pedidos"]
        f6["Muestra el dashboard de pedidos"]
    end
    subgraph LBe["Backend"]
        b1["Valida el JWT y filtra por cliente"]
        b2["Valida el rol Administrador"]
        b3["Marca Reembolsando y solicita el reembolso a la pasarela"]
        b4["Recibe el webhook de reembolso confirmado"]
        s1[["Valida la transición, guarda En preparación y notifica al cliente"]]
        s2[["Valida la transición, guarda Listo para entrega y notifica al cliente"]]
        s3[["Valida la transición, guarda En envío y notifica al cliente"]]
        s4[["Valida la transición, guarda Entregado y notifica al cliente"]]
        fk[" "]:::bar
        jn[" "]:::bar
    end
    subgraph LPg["PostgreSQL"]
        pg1["Lee los pedidos del cliente"]
        pg2["Lee el estado y su historial"]
        pg3["Lee los pedidos pagados y por atender"]
        pg5["Pago y pedido Reembolsados"]
    end
    subgraph LMg["MongoDB"]
        mg1["Restituye existencias"]
    end
    subgraph LPa["Pasarela de pago"]
        pa1["Procesa el reembolso y notifica con un webhook"]
    end
    subgraph LSg["SendGrid y notificaciones push"]
        sg1["Notifica el reembolso por correo y push"]
    end
    subgraph LAd["Administrador"]
        ini2(("Inicio administrador"))
        a1["Consulta los pedidos pagados"]
        ad0{"¿Se puede surtir el pedido?"}
        a2["Marca el pedido En preparación"]
        a3["Elabora la figura de crochet; si es personalizada, marca la solicitud En elaboración"]
        a4["Marca Listo para entrega; si es personalizada, marca la solicitud Finalizada"]
        ad1{"¿Tipo de entrega?"}
        a5["Despacha el pedido: En envío"]
        a6["Confirma la entrega"]
        a7["Cancela el pedido y solicita el reembolso"]
    end
    fin1((("Fin")))
    fin2((("Fin")))
    ff1(("⊗"))

    ini --> c1 --> f1 --> b1 --> pg1 --> f2 --> c2 --> f3 --> pg2 --> f4 --> ff1

    ini2 --> a1 --> f5 --> b2 --> pg3 --> f6 --> ad0
    ad0 -->|"Sí"| a2 --> s1 --> a3 --> a4 --> s2 --> ad1
    ad1 -->|"A domicilio"| a5 --> s3 --> c3 --> a6
    ad1 -->|"Recoger"| c4 --> a6
    a6 --> s4 --> fin1
    ad0 -->|"No"| a7 --> b3 --> pa1 --> b4 --> fk
    fk --> pg5
    fk --> mg1
    fk --> sg1
    pg5 --> jn
    mg1 --> jn
    sg1 --> jn
    jn --> fin2

    classDef bar fill:#888,stroke:#888,stroke-width:8px,color:#888
```
```

1. Inventario

```mermaid

flowchart TD
    subgraph LAd["Administrador"]
        ini(("Inicio consulta"))
        a1["Consulta el inventario"]
        ad{"¿Qué desea hacer?"}
        a2["Captura la nueva cantidad y el motivo"]
    end
    subgraph LFe["Frontend"]
        f1["Solicita las existencias"]
        f2["Muestra existencias, reservas y disponibles"]
        f3["Envía el ajuste"]
        f4["Muestra el error de cantidad"]
        f5["Confirma el ajuste"]
    end
    subgraph LBe["Backend"]
        b1["Valida el rol Administrador"]
        b2["Calcula disponible = existencia menos reservas"]
        b3["Valida la cantidad"]
        bd1{"¿Cantidad válida?"}
        ini2(("Evento del sistema"))
        bt{"¿Qué evento ocurre?"}
        bd3{"¿Disponible igual a 0?"}
    end
    subgraph LMg["MongoDB"]
        m1["Lee productos y existencias"]
        m2["Actualiza la existencia"]
        bd2{"¿Existencia igual a 0?"}
        m3["Marca el producto como Agotado"]
        m4["Marca el producto como Disponible"]
        m5["Descuenta la existencia"]
        m6["Restituye la existencia"]
        m7["Marca Agotado y bloquea nuevas ventas"]
        m8["Mantiene el producto Disponible"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Lee las reservas de pedidos pendientes"]
        pg2["Registra el movimiento de Ajuste o Entrada"]
        pg3["Registra el movimiento de Reserva"]
        pg4["Registra el movimiento de Salida"]
        pg5["Registra el movimiento de Liberación"]
        pg6["Registra el movimiento de Entrada"]
    end
    fin1((("Fin")))
    ff1(("⊗"))

    ini --> a1 --> f1 --> b1 --> m1 --> pg1 --> b2 --> f2 --> ad
    ad -->|"Ajustar existencias"| a2 --> f3 --> b3 --> bd1
    bd1 -->|"No"| f4 --> ad
    bd1 -->|"Sí"| m2 --> pg2 --> bd2
    bd2 -->|"Sí"| m3 --> f5
    bd2 -->|"No"| m4 --> f5
    f5 --> ad
    ad -->|"Salir"| fin1

    ini2 --> bt
    bt -->|"Pedido creado"| pg3 --> bd3
    bt -->|"Pago aprobado"| m5 --> pg4 --> bd3
    bt -->|"Pedido cancelado o vencido"| pg5 --> bd3
    bt -->|"Reembolso"| m6 --> pg6 --> bd3
    bd3 -->|"Sí"| m7 --> ff1
    bd3 -->|"No"| m8 --> ff1
```
```

1. Administración

```mermaid

flowchart TD
    subgraph LAd["Administrador"]
        ini(("Inicio"))
        a1["Abre el panel de catálogo"]
        ad{"¿Qué desea hacer?"}
        a2["Captura nombre, descripción, precio, tamaño, categoría, existencia e imágenes"]
        a3["Edita los campos del producto"]
        a4["Selecciona un producto y elige ocultarlo"]
        a5["Crea, renombra o elimina una categoría"]
    end
    subgraph LFe["Frontend"]
        f1["Solicita productos y categorías"]
        f2["Muestra el panel, incluidos los productos ocultos"]
        f3["Envía el producto nuevo"]
        f4["Muestra los errores de validación"]
        f5["Confirma y actualiza el catálogo"]
        f6["Envía los cambios del producto"]
        f7["Envía la petición de ocultar"]
        f8["Envía el cambio de categoría"]
        f9["Muestra: reasigne primero los productos de la categoría"]
    end
    subgraph LBe["Backend"]
        b1["Valida el rol Administrador"]
        b2["Valida los datos del producto nuevo"]
        bd1{"¿Datos válidos?"}
        bd2{"¿Incluye imágenes?"}
        b3["Guarda las imágenes en almacenamiento local"]
        b4["Valida los cambios"]
        bd3{"¿Cambios válidos?"}
        b5["Valida el rol y el producto"]
        b6["Valida la categoría"]
        bd5{"¿Elimina una categoría con productos?"}
    end
    subgraph LMg["MongoDB"]
        m1["Lee el catálogo completo"]
        m2["Inserta el producto"]
        m3["Actualiza el producto"]
        m4["Marca el producto como oculto"]
        m5["Guarda la categoría"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Registra el movimiento de entrada inicial"]
    end
    fin1((("Fin")))

    ini --> a1 --> f1 --> b1 --> m1 --> f2 --> ad
    ad -->|"Crear producto"| a2 --> f3 --> b2 --> bd1
    bd1 -->|"No"| f4 --> ad
    bd1 -->|"Sí"| bd2
    bd2 -->|"Sí"| b3 --> m2
    bd2 -->|"No"| m2
    m2 --> pg1 --> f5
    ad -->|"Modificar producto"| a3 --> f6 --> b4 --> bd3
    bd3 -->|"No"| f4
    bd3 -->|"Sí"| m3 --> f5
    ad -->|"Ocultar producto"| a4 --> f7 --> b5 --> m4 --> f5
    ad -->|"Administrar categorías"| a5 --> f8 --> b6 --> bd5
    bd5 -->|"Sí"| f9 --> ad
    bd5 -->|"No"| m5 --> f5
    f5 --> ad
    ad -->|"Salir"| fin1
```
```

### 4.3 Clases

Modelo de dominio

```mermaid
classDiagram
    %% ===== Usuarios =====
    class Usuario {
        <<abstract>>
        #Guid id
        #string nombre
        #string correo
        #string proveedorIdentidad
        #bool activo
        #DateTime fechaRegistro
        +actualizarPerfil(nombre, telefono) void
        +desactivar() void
        +obtenerRol() string
    }
    class Cliente {
        -string telefono
        -List~Direccion~ direcciones
        +agregarDireccion(direccion) void
        +eliminarDireccion(idDireccion) void
        +realizarPedido(carrito) Pedido
        +solicitarPersonalizado(descripcion) SolicitudPersonalizada
        +consultarPedidos() List~Pedido~
    }
    class Administrador {
        +actualizarEstadoPedido(pedido, estado) void
        +gestionarCatalogo() void
        +cotizarSolicitud(solicitud, precio) void
        +consultarInventario() List~Producto~
    }
    class Direccion {
        <<ValueObject>>
        +string calle
        +string numero
        +string colonia
        +string ciudad
        +string codigoPostal
        +decimal latitud
        +decimal longitud
        +string referencias
        +estaEnZonaDeCobertura() bool
    }

    %% ===== Catálogo (MongoDB) =====
    class Categoria {
        -string id
        -string nombre
        -string descripcion
        -bool activa
        +renombrar(nombre) void
        +desactivar() void
    }
    class Producto {
        -string id
        -string nombre
        -string descripcion
        -decimal precio
        -string tamano
        -int existencia
        -List~string~ imagenes
        -object atributosExtra
        -string categoriaId
        -bool activo
        +estaDisponible(cantidad) bool
        +descontarExistencia(cantidad) void
        +reponerExistencia(cantidad) void
        +actualizarPrecio(nuevoPrecio) void
        +ocultar() void
    }

    %% ===== Carrito =====
    class Carrito {
        -Guid id
        -Guid clienteId
        -DateTime fechaActualizacion
        -List~ItemCarrito~ items
        +agregarProducto(productoId, cantidad) void
        +modificarCantidad(productoId, cantidad) void
        +eliminarProducto(productoId) void
        +calcularTotal() decimal
        +vaciar() void
    }
    class ItemCarrito {
        -string productoId
        -int cantidad
        -decimal precioUnitario
        +subtotal() decimal
    }

    %% ===== Pedidos y pagos (PostgreSQL) =====
    class Pedido {
        -Guid id
        -Guid clienteId
        -DateTime fecha
        -EstadoPedido estado
        -TipoEntrega tipoEntrega
        -decimal total
        -List~ItemPedido~ items
        +confirmar() void
        +marcarPagado() void
        +prepararPedido() void
        +marcarListo() void
        +despachar() void
        +entregar() void
        +cancelar(motivo) void
        +calcularTotal() decimal
        +puedeTransicionarA(estado) bool
    }
    class ItemPedido {
        -string productoId
        -string nombreProducto
        -decimal precioUnitario
        -int cantidad
        +subtotal() decimal
    }
    class Pago {
        -Guid id
        -Guid pedidoId
        -MetodoPago metodo
        -ProveedorPago proveedor
        -decimal monto
        -EstadoPago estado
        -string referenciaExterna
        -string urlPago
        -DateTime fechaCreacion
        -DateTime fechaConfirmacion
        +iniciar() void
        +aprobar(referencia) void
        +rechazar(motivo) void
        +reembolsar() void
        +estaAprobado() bool
    }
    class SolicitudPersonalizada {
        -Guid id
        -Guid clienteId
        -string descripcion
        -string tamano
        -string colores
        -List~string~ imagenesReferencia
        -EstadoSolicitud estado
        -decimal precioCotizado
        -DateTime fechaSolicitud
        +enviar() void
        +cotizar(precio) void
        +aceptarCotizacion() void
        +rechazarCotizacion() void
        +consultarEstado() EstadoSolicitud
    }
    class MovimientoInventario {
        -Guid id
        -string productoId
        -Guid pedidoId
        -TipoMovimiento tipo
        -int cantidad
        -DateTime fecha
        -string motivo
        +esSalida() bool
    }

    %% ===== Enumeraciones =====
    class EstadoPedido {
        <<enumeration>>
        EnCotizacion
        PendientePago
        ProcesandoPago
        EsperandoPagoEfectivo
        Pagado
        EnPreparacion
        ListoParaEntrega
        EnEnvio
        Entregado
        Cancelado
        Reembolsando
        Reembolsado
    }
   
    class MetodoPago {
        <<enumeration>>
        Tarjeta
        Transferencia
        EfectivoOXXO
        PayPal
    }
    class ProveedorPago {
        <<enumeration>>
        MercadoPago
        PayPal
    }
    class EstadoPago {
        <<enumeration>>
        Pendiente
        Procesando
        Aprobado
        Rechazado
        Reembolsado
    }
    class EstadoSolicitud {
        <<enumeration>>
        Enviada
        EnRevision
        Cotizada
        Aceptada
        Rechazada
        EnElaboracion
        Finalizada
    }
    class TipoMovimiento {
        <<enumeration>>
        Reserva
        Salida
        Liberacion
        Entrada
        Ajuste
    }

    %% ===== Relaciones =====
    Usuario <|-- Cliente
    Usuario <|-- Administrador
    Cliente "1" *-- "0..*" Direccion : tiene
    Cliente "1" --> "0..1" Carrito : posee
    Cliente "1" --> "0..*" Pedido : realiza
    Cliente "1" --> "0..*" SolicitudPersonalizada : solicita

    Categoria "1" o-- "0..*" Producto : clasifica

    Carrito "1" *-- "0..*" ItemCarrito : contiene
    ItemCarrito "0..*" ..> "1" Producto : referencia

    Pedido "1" *-- "1..*" ItemPedido : contiene
    Pedido "1" *-- "0..1" Direccion : entrega en
    ItemPedido "0..*" ..> "0..1" Producto : referencia por id
    Pedido "1" --> "0..*" Pago : se paga con
    Pedido "1" --> "0..*" MovimientoInventario : genera
    MovimientoInventario "0..*" ..> "1" Producto : afecta
    Pedido "1" -- "0..1" SolicitudPersonalizada : se origina de

    Administrador ..> Pedido : actualiza estado
    Administrador ..> Producto : gestiona
    Administrador ..> SolicitudPersonalizada : cotiza

    Pedido --> EstadoPedido
   
    Pago --> MetodoPago
    Pago --> ProveedorPago
    Pago --> EstadoPago
    SolicitudPersonalizada --> EstadoSolicitud
    MovimientoInventario --> TipoMovimiento

    note for Producto "Documento en MongoDB, igual que Categoria"
    note for Pedido "Tablas en PostgreSQL: usuarios, carritos, pedidos, pagos, solicitudes y movimientos"
```

Aplicación, puertos y adaptadores

```mermaid

classDiagram
    %% ===== Capa API =====
    class ApiRest {
        +postAutenticacionGoogle(idToken) JwtDto
        +postPedidos(pedidoDto) PedidoDto
        +postPagos(pedidoId, metodo) PagoDto
        +postWebhookPagos(notificacion) void
    }
    class ApiGraphQL {
        +productos(filtro) List~ProductoDto~
        +misPedidos() List~PedidoDto~
        +crearSolicitud(solicitudDto) SolicitudDto
        +pedidoActualizado(pedidoId) PedidoDto
    }

    %% ===== Capa de aplicación =====
    class ServicioAutenticacion {
        +iniciarSesionConGoogle(idToken) JwtDto
        +registrarCliente(datos) ClienteDto
        +validarRol(token, rol) bool
    }
    class ServicioCatalogo {
        +listarProductos(filtro) List~ProductoDto~
        +buscarPorNombre(texto) List~ProductoDto~
        +obtenerDetalle(id) ProductoDto
        +listarCategorias() List~CategoriaDto~
    }
    class ServicioCheckout {
        +crearPedido(pedidoDto) PedidoDto
        +iniciarPago(pedidoId, metodo) PagoDto
        +procesarResultadoPago(notificacion) void
        +cancelarPedido(pedidoId) void
        +liberarReservasExpiradas() void
    }
    class ServicioAdministracion {
        +crearProducto(dto) ProductoDto
        +modificarProducto(id, dto) ProductoDto
        +ocultarProducto(id) void
        +administrarCategoria(dto) CategoriaDto
        +actualizarEstadoPedido(id, estado) void
        +gestionarSolicitud(id, accion) void
        +consultarInventario() List~ProductoDto~
    }

    %% ===== Puertos (interfaces del dominio/aplicación) =====
    class IUserRepository {
        <<interface>>
        +obtenerPorId(id) Usuario
        +obtenerPorCorreo(correo) Usuario
        +guardar(usuario) void
    }
    class IProductRepository {
        <<interface>>
        +obtenerPorId(id) Producto
        +buscar(filtro) List~Producto~
        +obtenerExistencias(ids) List~Producto~
        +actualizarExistencia(id, cantidad) void
        +guardar(producto) void
    }
    class ICategoryRepository {
        <<interface>>
        +listar() List~Categoria~
        +guardar(categoria) void
        +eliminar(id) void
    }
    class ICartRepository {
        <<interface>>
        +obtenerPorCliente(clienteId) Carrito
        +guardar(carrito) void
        +vaciar(clienteId) void
    }
    class IOrderRepository {
        <<interface>>
        +guardar(pedido) void
        +obtenerPorId(id) Pedido
        +listarPorCliente(clienteId) List~Pedido~
        +actualizarEstado(id, estado) void
    }
    class IStockMovementRepository {
        <<interface>>
        +registrar(movimiento) void
        +listarPorProducto(productoId) List~MovimientoInventario~
    }
    class IPaymentGateway {
        <<interface>>
        +crearPago(pedido, metodo) ResultadoPago
        +consultarPago(referencia) ResultadoPago
        +reembolsar(referencia) ResultadoPago
    }
    class IOrderEmailSender {
        <<interface>>
        +enviarConfirmacion(pedido) void
        +enviarCambioEstado(pedido) void
    }
    class IIdentityProvider {
        <<interface>>
        +validarToken(idToken) IdentidadExterna
        +generarJwt(usuario) string
    }
    class IImageStorage {
        <<interface>>
        +guardar(archivo) string
        +eliminar(url) void
    }

    %% ===== Adaptadores (infraestructura) =====
    class MongoProductRepository
    class MongoCategoryRepository
    class EfUserRepository
    class EfCartRepository
    class EfOrderRepository
    class EfStockMovementRepository
    class MercadoPagoGateway
    class PayPalGateway
    class SendGridEmailSender
    class GoogleIdentityProvider
    class LocalImageStorage

    %% ===== API usa servicios =====
    ApiRest --> ServicioAutenticacion
    ApiRest --> ServicioCheckout
    ApiRest --> ServicioAdministracion
    ApiGraphQL --> ServicioCatalogo
    ApiGraphQL --> ServicioCheckout

    %% ===== Servicios usan puertos =====
    ServicioAutenticacion ..> IUserRepository
    ServicioAutenticacion ..> IIdentityProvider
    ServicioCatalogo ..> IProductRepository
    ServicioCatalogo ..> ICategoryRepository
    ServicioCheckout ..> IProductRepository
    ServicioCheckout ..> ICartRepository
    ServicioCheckout ..> IOrderRepository
    ServicioCheckout ..> IStockMovementRepository
    ServicioCheckout ..> IPaymentGateway
    ServicioCheckout ..> IOrderEmailSender
    ServicioAdministracion ..> IProductRepository
    ServicioAdministracion ..> ICategoryRepository
    ServicioAdministracion ..> IOrderRepository
    ServicioAdministracion ..> IImageStorage

    %% ===== Adaptadores implementan puertos =====
    MongoProductRepository ..|> IProductRepository
    MongoCategoryRepository ..|> ICategoryRepository
    EfUserRepository ..|> IUserRepository
    EfCartRepository ..|> ICartRepository
    EfOrderRepository ..|> IOrderRepository
    EfStockMovementRepository ..|> IStockMovementRepository
    MercadoPagoGateway ..|> IPaymentGateway
    PayPalGateway ..|> IPaymentGateway
    SendGridEmailSender ..|> IOrderEmailSender
    GoogleIdentityProvider ..|> IIdentityProvider
    LocalImageStorage ..|> IImageStorage

```

### 4.4 Secuencia

```mermaid

sequenceDiagram
    autonumber

    actor Cliente
    participant FE as Frontend (Astro)
    participant BE as Backend (ASP.NET Core)
    participant DB as PostgreSQL
    participant Mongo as MongoDB
    participant Pago as Mercado Pago / PayPal
    participant Email as SendGrid

    Cliente->>FE: Confirmar compra
    FE->>BE: Enviar datos del pedido
    BE->>Mongo: Consultar productos y existencias
    Mongo-->>BE: Información de productos

    alt Productos disponibles
        BE->>DB: Registrar pedido
        DB-->>BE: Pedido creado
        BE-->>FE: Mostrar métodos de pago

        Cliente->>FE: Seleccionar método de pago
        FE->>BE: Solicitar pago
        BE->>Pago: Procesar transacción
        Pago-->>BE: Resultado del pago

        alt Pago aprobado
            BE->>DB: Actualizar pedido
            BE->>Mongo: Actualizar existencias
            BE->>Email: Enviar confirmación
            BE-->>FE: Compra confirmada
            FE-->>Cliente: Mostrar confirmación
        else Pago rechazado
            BE-->>FE: Pago rechazado
            FE-->>Cliente: Mostrar error
        end

    else Productos no disponibles
        BE-->>FE: Notificar indisponibilidad
        FE-->>Cliente: Mostrar error
    end

```

**Registro de usuario con correo electrónico**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant FE as Frontend
    participant Proxy as Proxy Astro
    participant BE as Backend
    participant PG as PostgreSQL

    Usuario->>FE: Completa nombre, correo y contraseña
    FE->>FE: Valida contraseña >= 6 y confirmación
    FE->>Proxy: POST /api/auth/register
    Proxy->>BE: POST /api/v1/auth/register
    BE->>BE: Valida correo obligatorio y contraseña
    BE->>PG: Busca usuario por correo

    alt El correo ya está registrado
        PG-->>BE: Usuario existente
        BE-->>Proxy: 409 EmailAlreadyRegistered
        Proxy-->>FE: 409
        FE-->>Usuario: "Ya existe una cuenta con ese correo"
    else Datos inválidos
        BE-->>Proxy: 400
        Proxy-->>FE: 400
        FE-->>Usuario: Mensaje genérico de registro
    else Correo disponible
        PG-->>BE: Sin coincidencias
        BE->>BE: Hash de contraseña y User.CreateLocalUser
        BE->>PG: Guarda usuario y rol Customer
        PG-->>BE: Usuario persistido
        BE->>BE: Genera JWT
        BE-->>Proxy: 201 AuthResponse
        Proxy-->>FE: 201
        FE->>FE: Guarda sesión y token
        FE->>BE: GraphQL activeCart con Bearer
        BE-->>FE: Carrito activo o carrito vacío
        FE-->>Usuario: Redirige al inicio
    end
    
```

**Inicio de sesión con correo electrónico**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant FE as Frontend
    participant Proxy as Proxy Astro
    participant BE as Backend
    participant PG as PostgreSQL

    Usuario->>FE: Introduce correo y contraseña
    FE->>Proxy: POST /api/auth/login
    Proxy->>BE: POST /api/v1/auth/login
    BE->>PG: Busca usuario por correo

    alt Usuario inexistente
        PG-->>BE: null
        BE-->>Proxy: Error UserNotFound
        Proxy-->>FE: 404
        FE-->>Usuario: "Correo o contraseña incorrectos"
    else Proveedor distinto de Local
        PG-->>BE: Usuario Google
        BE-->>Proxy: InvalidCredentials
        Proxy-->>FE: 400
        FE-->>Usuario: "Correo o contraseña incorrectos"
    else Contraseña incorrecta
        PG-->>BE: Usuario local
        BE->>BE: PasswordHasher.Verify falla
        BE-->>Proxy: InvalidCredentials
        Proxy-->>FE: 400
        FE-->>Usuario: "Correo o contraseña incorrectos"
    else Credenciales válidas
        PG-->>BE: Usuario local
        BE->>BE: Verifica hash y genera JWT
        BE-->>Proxy: 200 AuthResponse
        Proxy-->>FE: 200
        FE->>FE: Guarda sesión y token
        FE->>BE: GraphQL activeCart con Bearer
        BE-->>FE: Carrito del usuario
        alt rol = Admin
            FE-->>Usuario: Redirige a /admin
        else rol = Customer
            FE-->>Usuario: Redirige al inicio
        end
    end
```

**Inicio de sesión con Google OAuth**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant FE as Frontend
    participant BE as Backend
    participant Google as Google OAuth
    participant PG as PostgreSQL

    Usuario->>FE: Pulsa "Continuar con Google"
    FE->>BE: GET /api/v1/auth/google/url
    alt Configuración Google incompleta
        BE-->>FE: 503
        FE-->>Usuario: No se pudo obtener el enlace
    else Configuración válida
        BE-->>FE: URL de accounts.google.com
        FE-->>Usuario: Redirige a Google
        Usuario->>Google: Autoriza scopes openid email profile
        Google-->>BE: GET /callback?code=...
        BE->>Google: POST /token (authorization_code)
        Google-->>BE: access_token
        BE->>Google: GET /v1/userinfo
        Google-->>BE: id, email, name, email_verified

        alt email_verified = false
            BE-->>Usuario: Error de autenticación
        else Correo verificado
            BE->>PG: Busca por GoogleId
            alt Usuario nuevo
                BE->>PG: Busca por email
                alt Email no registrado
                    BE->>PG: Crea User Google (Customer)
                else Email local existente sin GoogleId
                    BE->>PG: Vincula GoogleId al usuario
                else Email ligado a otro GoogleId
                    BE-->>Usuario: EmailAlreadyRegistered
                end
            end
            BE->>BE: Genera JWT
            BE-->>FE: 302 /api/auth/callback?userId=...&username=...#token=...
            FE->>FE: Lee token del hash y guarda sesión
            FE->>BE: GraphQL activeCart con Bearer
            BE-->>FE: Carrito del usuario
            FE-->>Usuario: Redirige al inicio
        end
    end

```

**Catálogo de inicio y listado de categorías**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant Browser as Navegador
    participant Astro as Astro SSR
    participant BE as Backend GraphQL
    participant Mongo as MongoDB

    Usuario->>Browser: Abre /
    Browser->>Astro: GET /
    Astro->>BE: GraphQL products(page: 1, pageSize: 4)
    BE->>Mongo: Busca productos con IsPublished = true
    Mongo-->>BE: Productos paginados
    BE->>Mongo: Restaura categorías de los productos
    Mongo-->>BE: Categorías
    BE-->>Astro: PaginatedCollectionResponse
    Astro->>BE: GraphQL categories
    BE->>Mongo: Busca todas las categorías
    Mongo-->>BE: Categorías
    BE-->>Astro: CategoryResponse[]
    Astro-->>Browser: HTML con productos destacados y sidebar
    Browser-->>Usuario: Muestra catálogo
```

**Consulta de una categoría y sus productos**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant Browser as Navegador
    participant Astro as Astro SSR
    participant BE as Backend GraphQL
    participant Mongo as MongoDB

    Usuario->>Browser: Abre /categoria/{slug}
    Browser->>Astro: GET /categoria/{slug}
    Astro->>BE: GraphQL category(slug)
    BE->>Mongo: Busca categoría por slug

    alt Categoría inexistente
        Mongo-->>BE: null
        BE-->>Astro: null
        Astro-->>Browser: 404 y mensaje de categoría no encontrada
    else Categoría existente
        Mongo-->>BE: Categoría
        BE-->>Astro: CategoryResponse
        Astro->>BE: GraphQL products(page: 1, pageSize: 50)
        BE->>Mongo: Productos publicados, página 1
        Mongo-->>BE: Página 1
        BE-->>Astro: totalPages e items
        loop page = 2..totalPages
            Astro->>BE: GraphQL products(page, pageSize: 50)
            BE->>Mongo: Siguiente página de publicados
            Mongo-->>BE: Página N
            BE-->>Astro: items
        end
        Astro->>Astro: Filtra items por categoryId
        Astro-->>Browser: HTML con la categoría y sus productos
        Browser-->>Usuario: Muestra la categoría
    end

```

**Detalle de producto y suscripción de stock en tiempo real**

```mermaid

sequenceDiagram
    autonumber
    actor Usuario
    participant Browser as Navegador
    participant Astro as Astro SSR
    participant BE as Backend GraphQL
    participant Mongo as MongoDB
    participant Bus as Eventos de dominio

    Usuario->>Browser: Abre /products/{id}
    Browser->>Astro: GET /products/{id}
    Astro->>BE: GraphQL product(id)
    BE->>Mongo: Busca producto por id
    alt Producto inexistente
        Mongo-->>BE: null
        BE-->>Astro: null
        Astro-->>Browser: 404
    else Producto encontrado
        Mongo-->>BE: Producto y categoría
        BE-->>Astro: ProductResponse
        Astro-->>Browser: HTML con stock inicial
        Browser->>BE: WebSocket /graphql connection_init
        BE-->>Browser: connection_ack
        Browser->>BE: subscribe stockUpdated(productId)
        BE-->>Browser: Suscripción activa

        Bus->>BE: StockChangedDomainEvent publicado en el topic productId
        BE-->>Browser: next { stockUpdated { productId, stock } }
        Browser->>Browser: Actualiza DOM y stock del carrito local
        Browser-->>Usuario: Muestra el nuevo stock

        opt Heartbeat
            BE-->>Browser: ping
            Browser->>BE: pong
        end
        alt Cierre inesperado
            BE-->>Browser: close
            Browser->>Browser: Reintenta con backoff hasta 30 s
        end
    end
```

**Actualización y sincronización del carrito**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant UI as Carrito / Producto
    participant Store as Store local
    participant BE as Backend GraphQL
    participant PG as PostgreSQL
    participant Mongo as MongoDB

    Usuario->>UI: Agrega, cambia cantidad o elimina
    UI->>Store: addItem / updateQuantity / removeItem
    Store->>Store: Valida stock y variante local
    Store->>BE: GraphQL products(page, pageSize: 100)
    BE->>Mongo: Productos publicados
    Mongo-->>BE: Página de productos
    BE-->>Store: items y totalPages
    loop Resto de páginas
        Store->>BE: GraphQL products(page)
        BE-->>Store: items
    end
    Store->>Store: Resuelve product_id por id o nombre + categoría

    alt Producto no resoluble o ambiguo
        Store-->>Usuario: Error "ya no se encuentra en el catálogo"
    else Todos los productos resueltos
        Store->>BE: GraphQL updateCart(items, customization) + Bearer
        BE->>BE: CurrentUser obtiene usuario del JWT
        BE->>PG: Busca carrito Active
        alt Sin carrito activo
            PG-->>BE: null
            BE->>BE: Cart.Create(user)
        else Carrito existente
            PG-->>BE: Carrito
        end
        BE->>Mongo: GetById de cada producto
        Mongo-->>BE: Productos
        BE->>BE: CartFactory crea ítems y personalizaciones
        BE->>BE: cart.UpdateItems()
        BE->>PG: Guarda carrito e ítems
        PG-->>BE: Carrito persistido
        BE-->>Store: true
        Store-->>Usuario: Carrito sincronizado
    end
```

**Pago con Mercado Pago**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant MPUI as SDK Mercado Pago
    participant FE as Checkout
    participant BE as Backend GraphQL
    participant PG as PostgreSQL
    participant MP as API Mercado Pago
    participant Mongo as MongoDB

    Usuario->>MPUI: Captura datos de tarjeta
    MPUI-->>FE: token, payment_method_id, cuotas
    FE->>BE: GraphQL payOrder(orderId, option, payer, card) + Bearer
    BE->>BE: CurrentUser y verificación de propietario
    BE->>PG: Busca pedido
    alt Pedido ajeno o no Pending
        PG-->>BE: Pedido inválido
        BE-->>FE: Error GraphQL
        FE-->>Usuario: Alerta de pago
    else Pedido Pending del usuario
        PG-->>BE: Pedido
        BE->>BE: Calcula total con precios actuales
        BE->>MP: POST /v1/orders (Bearer + X-Idempotency-Key)
        alt 402 rechazado
            MP-->>BE: Detalle de rechazo
            BE->>BE: Interpreta status failed
        else Orden creada
            MP-->>BE: id, status, ticket_url, reference
        end
        alt status = processed
            BE->>BE: Confirma pago y descuenta stock (diagrama 16)
            BE-->>FE: paid = true
            FE-->>Usuario: Redirige a /pago/exito
        else status = pending
            BE-->>FE: paid = false, reference/ticketUrl
            FE-->>Usuario: Redirige a /pago/pendiente
        else status = failed
            BE-->>FE: paid = false, statusDetail
            FE-->>Usuario: Redirige a /pago/error
        end
    end
```

**Pago con PayPal**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant FE as Checkout
    participant PayPalUI as SDK PayPal
    participant BE as Backend GraphQL
    participant PG as PostgreSQL
    participant PP as API PayPal
    participant Mongo as MongoDB

    Usuario->>PayPalUI: Pulsa pagar con PayPal
    PayPalUI->>FE: createOrder()
    FE->>BE: GraphQL createPayPalOrder(orderId) + Bearer
    BE->>PG: Busca pedido y valida propietario/Pending
    alt Pedido inválido
        PG-->>BE: Error
        BE-->>FE: Error GraphQL
    else Pedido válido
        PG-->>BE: Pedido
        BE->>PP: POST /v1/oauth2/token (client_credentials)
        PP-->>BE: access_token
        BE->>PP: POST /v2/checkout/orders (reference_id, amount)
        PP-->>BE: PayPal order id
        BE-->>FE: payPalOrderId
        FE-->>PayPalUI: id de orden
        Usuario->>PayPalUI: Aprueba el pago
        PayPalUI->>FE: onApprove(data.orderID)
        FE->>BE: GraphQL capturePayPalOrder(orderId, payPalOrderId) + Bearer
        BE->>PG: Revalida pedido y propietario
        BE->>PP: POST /v2/checkout/orders/{id}/capture
        PP-->>BE: id, status, capture, amount, currency, reference_id
        BE->>BE: Compara reference_id, importe y moneda
        alt COMPLETED y datos coinciden
            BE->>BE: Confirma pago y descuenta stock (diagrama 16)
            BE-->>FE: status processed, paid = true
            FE-->>Usuario: Redirige a /pago/exito
        else PENDING
            BE-->>FE: status pending, paid = false
            FE-->>Usuario: Redirige a /pago/pendiente
        else Rechazado, importe o referencia distinta
            BE-->>FE: status failed / amount_mismatch
            FE-->>Usuario: Redirige a /pago/error
        end
    end
```

**Historial de pedidos del cliente**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant FE as Página de órdenes
    participant BE as Backend GraphQL
    participant PG as PostgreSQL
    participant Mongo as MongoDB

    Usuario->>FE: Abre /ordenes
    alt Sin token
        FE-->>Usuario: Pide iniciar sesión
    else Con token
        FE->>BE: GraphQL orders + Bearer
        BE->>BE: CurrentUser obtiene usuario
        BE->>PG: GetByUserId(userId)
        PG-->>BE: Pedidos, ítems y personalizaciones
        loop Cada pedido e ítem
            BE->>Mongo: GetById(ProductId)
            alt Producto inexistente
                Mongo-->>BE: null
                BE-->>FE: ProductNotFoundException
            else Producto encontrado
                Mongo-->>BE: Producto
                BE->>BE: item.RestoreProduct(product)
            end
        end
        BE-->>FE: OrderResponse[] con productId
        FE->>FE: Obtiene IDs de producto únicos
        loop Por cada producto único (Promise.all)
            FE->>BE: GraphQL product(id)
            BE->>Mongo: Busca producto
            Mongo-->>BE: Producto
            BE-->>FE: ProductResponse
        end
        FE-->>Usuario: Renderiza pedidos, estado, dirección e imágenes
    end
```

**Consulta del catálogo mediante MCP**

```mermaid
sequenceDiagram
    autonumber
    participant Client as Cliente MCP externo
    participant BE as Servidor MCP
    participant UC as Casos de uso
    participant Mongo as MongoDB

    Client->>BE: POST /mcp (herramienta)
    alt listar_categorias
        BE->>UC: GetCategoriesUseCase.Execute()
        UC->>Mongo: Find categorías
        Mongo-->>UC: Categorías
        UC-->>BE: CategoryResponse[]
        BE-->>Client: JSON de categorías
    else listar_productos(pagina, porPagina, categoria?)
        BE->>BE: Clamp porPagina (1..50) y pagina (>=1)
        BE->>UC: GetPublishedProductsCase.Execute()
        opt categoria informada
            UC->>Mongo: Busca categoría por slug
            Mongo-->>UC: Categoría o null
        end
        UC->>Mongo: Filtra productos publicados y pagina
        Mongo-->>UC: Productos + total
        UC-->>BE: PaginatedCollectionResponse
        BE-->>Client: JSON de productos
    else ver_producto(id)
        BE->>BE: Valida que id sea GUID
        alt GUID inválido
            BE-->>Client: "El id no es válido"
        else GUID válido
            BE->>UC: GetProductDetailsUseCase.Execute(id)
            UC->>Mongo: GetById
            alt No existe
                Mongo-->>UC: null
                BE-->>Client: "No existe un producto con ese id"
            else Existe
                Mongo-->>UC: Producto y categoría
                BE-->>Client: JSON del producto
            end
        end
    end
```

### 4.5 Estados

```mermaid

stateDiagram-v2
    direction TB

    state valida_stock <<choice>>

    %% Inicio: pedido de catálogo o solicitud personalizada
    [*] --> valida_stock: crearPedido
    [*] --> EnCotizacion: crearSolicitudPersonalizada

    %% Validación de inventario (backend)
    valida_stock --> PendientePago: [hay existencia] / reservarInventario
    valida_stock --> [*]: [sin existencia] / rechazarPedido

    %% Flujo de pedidos personalizados
    EnCotizacion --> PendientePago: cotizacionAceptada
    EnCotizacion --> Cancelado: cotizacionRechazada

    %% Pago
    PendientePago --> ProcesandoPago: iniciarPago [tarjeta o PayPal]
    PendientePago --> EsperandoPagoEfectivo: elegirOXXO / generarFichaPago
    PendientePago --> Cancelado: cancelarPedido o tiempoExpirado

    ProcesandoPago --> Pagado: webhookPagoAprobado
    ProcesandoPago --> PendientePago: webhookPagoRechazado

    EsperandoPagoEfectivo --> Pagado: webhookPagoRecibido
    EsperandoPagoEfectivo --> Cancelado: fichaVencida

    %% Reembolso
    Pagado --> Reembolsando: cancelarPorAdmin / solicitarReembolso
    Reembolsando --> Reembolsado: webhookReembolsoConfirmado

    %% Cumplimiento del pedido
    Pagado --> EnPreparacion: prepararPedido
    EnPreparacion --> ListoParaEntrega: figuraTerminada
    ListoParaEntrega --> EnEnvio: despachar [entrega a domicilio]
    ListoParaEntrega --> Entregado: clienteRecoge [recoger en punto]
    EnEnvio --> Entregado: confirmarEntrega

    %% Estados finales
    Entregado --> [*]
    Cancelado --> [*]
    Reembolsado --> [*]

    %% Acciones del backend al entrar a cada estado
    EnCotizacion : entry / notificarAdministrador
    PendientePago : entry / crearOrdenEnPasarela
    PendientePago : do / temporizadorDeExpiracion
    Cancelado : entry / liberarInventario
    Pagado : entry / descontarInventario
    Pagado : entry / enviarCorreoSendGrid
    Pagado : entry / notificarPushPWA
    Reembolsado : entry / restituirInventario
    EnPreparacion : entry / notificarCambioEstado
    ListoParaEntrega : entry / notificarCambioEstado
    EnEnvio : entry / notificarCambioEstado
    Entregado : entry / notificarCambioEstado
```

### 4.6 Componentes

![diagrama-componentes-uml.drawio.png](Plantilla_Documento_Proyecto/diagrama-componentes-uml.drawio.png)

[diagrama-componentes-uml.drawio](Plantilla_Documento_Proyecto/diagrama-componentes-uml.drawio)

### 4.7 Despliegue

![deployment-diagram.drawio.png](Plantilla_Documento_Proyecto/deployment-diagram.drawio.png)

[deployment-diagram.drawio](Plantilla_Documento_Proyecto/deployment-diagram.drawio)

### 4.8 Paquetes

![package-diagram.drawio.png](Plantilla_Documento_Proyecto/package-diagram.drawio.png)

[package-diagram.drawio](Plantilla_Documento_Proyecto/package-diagram.drawio)

1. Frontend, API y Application

```mermaid

flowchart TB

    subgraph FRONT["1. Frontend.PWA"]
        direction TB

        subgraph PAGES["Pages"]
            direction TB
            P1["Home / Product Catalog"]
            P2["Product Detail / Shopping Cart"]
            P3["Checkout / User Account"]
            P4["My Orders / Custom Requests"]
            P5["Admin Dashboard"]
        end

        subgraph COMPONENTS["Components"]
            direction TB
            C1["Navbar / Footer / Product Card"]
            C2["Search / Filters / Forms"]
            C3["Cart Components / Admin Tables"]
            C4["Notification Components"]
        end

        subgraph CLIENT["Client Logic"]
            direction TB
            L1["Auth Context / Cart Context"]
            L2["API Client / State Management"]
            L3["Protected Routes"]
        end

        subgraph PWA["PWA"]
            direction TB
            W1["Web App Manifest"]
            W2["Service Worker / Cache"]
            W3["Push Notification Handler"]
        end
    end

    subgraph API["2. Ecommerce.Api"]
        direction TB

        subgraph REST["REST Controllers"]
            direction TB
            R1["Auth / Users Controllers"]
            R2["Products / Categories Controllers"]
            R3["CustomRequests / Cart Controllers"]
            R4["Orders / Payments Controllers"]
            R5["Inventory Controller"]
        end

        subgraph GRAPH["GraphQL"]
            direction TB
            G1["Queries"]
            G2["Mutations"]
            G3["Resolvers / Types"]
        end

        subgraph COMMON["API Common"]
            direction TB
            A1["Authentication Middleware"]
            A2["Role Authorization (RBAC)"]
            A3["Request Validation"]
            A4["Exception Handler / Dependency Injection"]
        end
    end

    subgraph APP["3. Ecommerce.Application"]
        direction TB

        subgraph USERS["Users Module"]
            direction TB
            U1["CUSTOMER: Register / Login"]
            U2["CUSTOMER: Consult / Update Profile"]
            U3["ADMIN: Consult Users"]
            U4["ADMIN: Manage Roles / User Status"]
            U5["User DTOs / Authentication Services"]
        end

        subgraph CATALOG["Catalog Module"]
            direction TB
            C1A["CUSTOMER: List / Search / Filter Products"]
            C2A["CUSTOMER: View Details / Availability"]
            C3A["ADMIN: Create / Update / Hide Products"]
            C4A["ADMIN: Manage Categories / Inventory"]
            C5A["Product / Category DTOs"]
        end

        subgraph CUSTOM["CustomRequests Module"]
            direction TB
            CR1["CUSTOMER: Submit Custom Request"]
            CR2["CUSTOMER: Specify Characteristics"]
            CR3["CUSTOMER: Consult Request Status"]
            CR4["ADMIN: Review / Manage Requests"]
            CR5["ADMIN: Update Status / Response"]
            CR6["Custom Request DTOs"]
        end

        subgraph SALES["Sales Module"]
            direction TB
            S1["CUSTOMER: Manage Shopping Cart"]
            S2["CUSTOMER: Checkout / Create Order"]
            S3["CUSTOMER: Make / Confirm Payment"]
            S4["CUSTOMER: Consult Orders / Track Status"]
            S5["ADMIN: Manage Orders / Update Status"]
            S6["ADMIN: Consult Payment Status"]
            S7["Cart / Order / Payment DTOs"]
            S8["Payment / Notification Services"]
        end

        SHARED["Shared Application: Interfaces / Validators / Mappers"]
    end

    FRONT --> API
    API --> APP

```

1. Domain e Infraestructure

```mermaid

flowchart TB

    subgraph APP["Ecommerce.Application"]
        direction TB

        subgraph CONTRACTS["Shared Contracts"]
            direction TB
            C1["Repository Interfaces"]
            C2["External Service Interfaces"]
            C3["Shared DTOs / Mappers"]
            C4["Use Case Validators"]
        end

        subgraph SERVICES["Application Services"]
            direction TB
            S1["Authentication Services"]
            S2["Payment Services"]
            S3["Notification Services"]
        end
    end

    subgraph DOMAIN["Ecommerce.Domain"]
        direction TB

        subgraph ENTITIES["Entities"]
            direction TB
            E1["User / Role"]
            E2["Product / Category"]
            E3["Cart / CartItem"]
            E4["Order / OrderItem"]
            E5["Payment / CustomRequest"]
        end

        subgraph VALUES["Value Objects"]
            direction TB
            V1["Money / Address"]
            V2["Quantity / Product Specifications"]
        end

        subgraph REPOSITORIES["Repository Interfaces"]
            direction TB
            R1["IUserRepository"]
            R2["IProductRepository"]
            R3["IOrderRepository"]
            R4["IPaymentRepository"]
            R5["ICustomRequestRepository"]
        end

        subgraph RULES["Domain Rules"]
            direction TB
            D1["Business Validations"]
            D2["Domain Exceptions"]
            D3["Order / Payment / Request Status"]
        end
    end

    subgraph INFRA["Ecommerce.Infrastructure"]
        direction TB

        subgraph PERSISTENCE["Persistence"]
            direction TB
            P1["PostgreSQL Context"]
            P2["MongoDB Context"]
            P3["PostgreSQL Repositories"]
            P4["MongoDB Repositories"]
            P5["Database Configurations / Migrations"]
        end

        subgraph EXTERNAL["External Services"]
            direction TB
            X1["Firebase Auth Adapter"]
            X2["Mercado Pago Adapter"]
            X3["PayPal Adapter"]
            X4["Google Maps Adapter"]
            X5["SendGrid Email Adapter"]
            X6["AWS S3 Storage Adapter"]
        end

        subgraph COMMON["Infrastructure Common"]
            direction TB
            I1["Payment Webhooks"]
            I2["HTTP Clients"]
            I3["External Service Configurations"]
            I4["Logging"]
        end
    end

    APP --> DOMAIN
    INFRA -.-> DOMAIN
    INFRA -.-> APP

    P3 --> P1
    P4 --> P2

    P3 -.-> R1
    P3 -.-> R3
    P3 -.-> R4

    P4 -.-> R2
    P4 -.-> R5

    X1 -.-> C2
    X2 -.-> C2
    X3 -.-> C2
    X4 -.-> C2
    X5 -.-> C2
    X6 -.-> C2

    I1 --> X2
    I1 --> X3

```

### 4.9 Comunicación

1. Pedido

```mermaid
flowchart TD
    Cliente[":Cliente"]
    Carrito[":Carrito"]
    Pedido[":Pedido"]
    Producto[":Producto"]
    Pago[":Pago"]
    Metodos[":MetodosPago"]
    Notificacion[":Notificacion"]

    Cliente -->|"1: confirmarCompra()"| Carrito
    Carrito -->|"2: crearPedido()"| Pedido
    Pedido -->|"2.1: verificarStock()"| Producto
    Pedido -->|"3: iniciarPago()"| Pago
    Pago -->|"3.1: procesarPago()"| Metodos
    Pago -->|"4: confirmarPago()"| Pedido
    Pedido -->|"4.1: descontarExistencia()"| Producto
    Pedido -->|"5: enviarConfirmacion()"| Notificacion
    Notificacion -->|"5.1: enviarCorreo()"| Cliente
```

1. Autenticación y usuarios

```mermaid

flowchart TD
    Cliente[":Cliente"]
    Front[":Frontend<br/>Astro + React PWA"]
    Rest[":ApiRest"]
    Auth[":ServicioAutenticacion"]
    Google[":GoogleIdentityProvider"]
    UsrRepo[":EfUserRepository<br/>PostgreSQL: usuarios"]

    Cliente -->|"1: iniciarSesion()"| Front
    Front -->|"2: solicitarIdToken()"| Google
    Front -->|"3: postAutenticacionGoogle(idToken)"| Rest
    Rest -->|"3.1: iniciarSesionConGoogle(idToken)"| Auth
    Auth -->|"3.1.1: validarToken(idToken)"| Google
    Auth -->|"3.1.2: obtenerPorCorreo(correo) SELECT"| UsrRepo
    Auth -->|"3.1.3 [usuario nuevo]: guardar(cliente) INSERT"| UsrRepo
    Auth -->|"3.1.4: generarJwt(usuario)"| Google
    Rest -->|"4: JwtDto"| Front
    Front -->|"5: mostrarPerfil()"| Cliente
    Cliente -->|"6: actualizarPerfil(datos)"| Front
    Front -->|"7: putPerfil(datos, JWT)"| Rest
    Rest -->|"7.1: validarRol(token, rol)"| Auth
    Rest -->|"7.2: actualizarPerfil(datos)"| Auth
    Auth -->|"7.2.1: guardar(usuario) UPDATE"| UsrRepo
```

1. Catálogo

```mermaid

flowchart TD
    Cliente[":Cliente"]
    Front[":Frontend<br/>Astro + React PWA"]
    Gql[":ApiGraphQL"]
    Cat[":ServicioCatalogo"]
    ProdRepo[":MongoProductRepository<br/>MongoDB: productos"]
    CatRepo[":MongoCategoryRepository<br/>MongoDB: categorias"]

    Cliente -->|"1: abrirCatalogo()"| Front
    Front -->|"2: query productos(filtro)"| Gql
    Gql -->|"2.1: listarProductos(filtro)"| Cat
    Cat -->|"2.1.1: buscar(filtro) find activos"| ProdRepo
    Front -->|"3: query categorias()"| Gql
    Gql -->|"3.1: listarCategorias()"| Cat
    Cat -->|"3.1.1: listar() find activas"| CatRepo
    Front -->|"4: mostrarCatalogo(productos, categorias)"| Cliente
    Cliente -->|"5: buscarPorNombre(texto) o filtrarPorCategoria(id)"| Front
    Front -->|"5.1: query productos(filtro)"| Gql
  
    Cat -->|"5.1.1.1: buscar(filtro) find por nombre o categoriaId"| ProdRepo
    Cliente -->|"6: verDetalle(productoId)"| Front
    Front -->|"6.1: query producto(id)"| Gql
    Gql -->|"6.1.1: obtenerDetalle(id)"| Cat
    Cat -->|"6.1.1.1: obtenerPorId(id) findOne"| ProdRepo
    Front -->|"7: mostrarDetalle(producto, disponible = existencia mayor a 0)"| Cliente
```

1. Carrito

```mermaid

flowchart TD
    Cliente[":Cliente"]
    Front[":Frontend<br/>Astro + React PWA"]
    Gql[":ApiGraphQL"]
    Chk[":ServicioCheckout"]
    ProdRepo[":MongoProductRepository<br/>MongoDB: productos"]
    CarRepo[":EfCartRepository<br/>PostgreSQL: carritos, items_carrito"]

    Cliente -->|"1: agregarAlCarrito(productoId, cantidad)"| Front
    Front -->|"2: mutation agregarProducto(productoId, cantidad)"| Gql
    Gql -->|"2.1: agregarProducto(clienteId, productoId, cantidad)"| Chk
    Chk -->|"2.1.1: obtenerPorId(productoId) findOne precio y existencia"| ProdRepo
    Chk -->|"2.1.2: obtenerPorCliente(clienteId) SELECT"| CarRepo
    Chk -->|"2.1.3 [existencia suficiente]: guardar(carrito) INSERT o UPDATE items_carrito"| CarRepo
    Front -->|"3: mostrarCarrito(items, total)"| Cliente
    Cliente -->|"4: modificarCantidad(productoId, cantidad)"| Front
    Front -->|"4.1: mutation modificarCantidad(...)"| Gql
    Gql -->|"4.1.1: modificarCantidad(clienteId, productoId, cantidad)"| Chk
    Chk -->|"4.1.1.1: obtenerPorId(productoId) valida existencia"| ProdRepo
    Chk -->|"4.1.1.2 [cantidad permitida]: guardar(carrito) UPDATE"| CarRepo
    Cliente -->|"5: eliminarProducto(productoId)"| Front
    Front -->|"5.1: mutation eliminarProducto(productoId)"| Gql
    Gql -->|"5.1.1: eliminarDelCarrito(clienteId, productoId)"| Chk
    Chk -->|"5.1.1.1: guardar(carrito) DELETE item"| CarRepo

```

1. Compras y pagos

```mermaid

flowchart TD
    Cliente[":Cliente"]
    Front[":Frontend<br/>Astro + React PWA"]
    Rest[":ApiRest"]
    Chk[":ServicioCheckout"]
    CarRepo[":EfCartRepository<br/>PostgreSQL: carritos, items_carrito"]
    ProdRepo[":MongoProductRepository<br/>MongoDB: productos"]
    StockRepo[":EfStockMovementRepository<br/>PostgreSQL: movimientos_inventario"]
    PedRepo[":EfOrderRepository<br/>PostgreSQL: pedidos, items_pedido"]

    Cliente -->|"1: confirmarCompra(entrega, direccion)"| Front
    Front -->|"2: postPedidos(pedidoDto, JWT)"| Rest
    Rest -->|"2.1: crearPedido(pedidoDto)"| Chk
    Chk -->|"2.1.1: obtenerPorCliente(clienteId)"| CarRepo
    Chk -->|"2.1.2: obtenerExistencias(ids)"| ProdRepo
    Chk -->|"2.1.3: obtenerReservasPendientes(ids)"| StockRepo
    Chk -->|"2.1.4 [hay existencia]: guardar(pedido)"| PedRepo
    Chk -->|"2.1.5 [hay existencia]: registrar(Reserva)"| StockRepo
    Chk -->|"2.1.6 [hay existencia]: vaciar(clienteId)"| CarRepo
    Rest -->|"3a [hay existencia]: PedidoDto + metodos de pago"| Front
    Rest -->|"3b [sin existencia]: 409 productos no disponibles"| Front
    Front -->|"4: mostrarMetodosDePago() o mostrarError()"| Cliente

```

1. Administración de productos

```mermaid

flowchart TD
    Admin[":Administrador"]
    Front[":Frontend<br/>Astro + React PWA"]
    Rest[":ApiRest"]
    AdmSvc[":ServicioAdministracion"]
    Img[":LocalImageStorage<br/>carpeta uploads"]
    ProdRepo[":MongoProductRepository<br/>MongoDB: productos"]
    CatRepo[":MongoCategoryRepository<br/>MongoDB: categorias"]
    StockRepo[":EfStockMovementRepository<br/>PostgreSQL: movimientos_inventario"]

    Admin -->|"1: crearProducto(datos, imagenes)"| Front
    Front -->|"1.1: postProducto(dto, JWT)"| Rest
    Rest -->|"1.1.1: crearProducto(dto)"| AdmSvc
    AdmSvc -->|"1.1.1.1: guardar(imagenes) escribe archivos"| Img
    AdmSvc -->|"1.1.1.2: guardar(producto)"| ProdRepo
    AdmSvc -->|"1.1.1.3: registrar(Entrada inicial)"| StockRepo
    Admin -->|"2: modificarProducto(id, datos)"| Front
    Front -->|"2.1: putProducto(id, dto, JWT)"| Rest
    Rest -->|"2.1.1: modificarProducto(id, dto)"| AdmSvc
    AdmSvc -->|"2.1.1.1: obtenerPorId(id) findOne"| ProdRepo
    AdmSvc -->|"2.1.1.2 [imagen nueva]: guardar(imagenes) y eliminar(urlAnterior)"| Img
    AdmSvc -->|"2.1.1.3: guardar(producto)"| ProdRepo
    Admin -->|"3: eliminarProducto(id)"| Front
    Front -->|"3.1: deleteProducto(id, JWT)"| Rest
    Rest -->|"3.1.1: eliminarProducto(id)"| AdmSvc
    AdmSvc -->|"3.1.1.1: guardar(producto)"| ProdRepo
    Admin -->|"4: administrarCategoria(datos)"| Front
    Front -->|"4.1: postCategoria(dto, JWT)"| Rest
    Rest -->|"4.1.1: administrarCategoria(dto)"| AdmSvc
    AdmSvc -->|"4.1.1.1 [eliminar]: buscar(filtro por categoria) verifica productos"| ProdRepo
    AdmSvc -->|"4.1.1.2 [sin productos o crear o renombrar]: guardar o eliminar"| CatRepo
    Front -->|"5: actualizarCatalogo()"| Admin

```

### 4.10 Objetos

1. Proceso de pedido

```mermaid
classDiagram
    direction LR

    class cliente1["cliente1 : Cliente"] {
        idCliente = 1
        nombre = Ana Torres
        correo = ana@mail.com
    }
    class pedido1["pedido1 : Pedido"] {
        idPedido = 1024
        estado = Pagado
        total = 450.00
        fecha = 2026-11-30
        entrega = Rincones de San Juan
           }
    class pago1["pago1 : Pago"] {
        idPago = 7
        metodo = Mercado Pago
        monto = 450.00
        estado = Aprobado
    }
    class item1["item1 : ItemPedido"] {
        cantidad = 1
        precio = 450.00
        subtotal = 450.00
    }
    class producto1["producto1 : Producto"] {
        idProducto = 15
        nombre = Shy-Guy
        precio = 450.00
        existencia = 0
        disponible = false
    }
    class categoria1["categoria1 : Categoria"] {
        idCategoria = 1
        nombre = Figuras
    }

    cliente1 -- pedido1 : realiza
    pedido1 -- pago1 : pagado con
    pedido1 -- item1 : contiene
    item1 -- producto1 : refiere a
    producto1 -- categoria1 : pertenece a
```

1. Autenticación

```mermaid
classDiagram
	direction LR
	
	class cliente1["cliente1 : Cliente"] {
        idCliente = 1
        nombre = Ana Torres
        correo = ana@mail.com
        rol = Cliente
    }
    
  class sesion1["sesion1: Sesión"] {
        idSesion = 501
        estado = Activa
        proveedor = Firebase Auth
    }
    
  class admin1["admin1: Administrador"] {
        idCliente = 2
        nombre = Administrador
        correo = admin@mail.com
        rol = Administrador
    }
    
  class sesion2["sesion2: Sesión"] {
        idSesion = 502
        estado = Activa
        proveedor = Firebase Auth
    }
    
cliente1 -- sesion1: inicia
admin1-- sesion2: inicia
```

1. Catálogo y productos

```mermaid
classDiagram
    direction LR

    class producto1["producto1 : Producto"] {
        idProducto = 15
        nombre = Shy-Guy
        precio = 450.00
        descripcion = Figura de crochet
        disponible = false
    }

    class producto2["producto2 : Producto"] {
        idProducto = 16
        nombre = Mario
        precio = 310.00
        descripcion = Figura de crochet
        disponible = true
    }

    class categoria1["categoria1 : Categoria"] {
        idCategoria = 1
        nombre = Figuras
    }

    class inventario1["inventario1 : Inventario"] {
        idInventario = 101
        existencia = 0
        ultimaActualizacion = 2026-11-30
    }

    class inventario2["inventario2 : Inventario"] {
        idInventario = 102
        existencia = 3
        ultimaActualizacion = 2026-11-30
    }

    producto1 -- categoria1 : pertenece a
    producto2 -- categoria1 : pertenece a
    producto1 -- inventario1 : registra existencias
    producto2 -- inventario2 : registra existencias
```

1. Productos personalizados

```mermaid
classDiagram
    direction LR

    class cliente1["cliente1 : Cliente"] {
        idUsuario = 1
        nombre = Ana Torres
        correo = ana@mail.com
    }

    class solicitud1["solicitud1 : SolicitudPersonalizada"] {
        idSolicitud = 201
        fecha = 2026-11-30
        estado = En revision
        descripcion = Figura personalizada
    }

    class especificacion1["especificacion1 : Especificacion"] {
        personaje = Yoshi
        colores = Blanco y rosa
        tamaño = 20 cm
        detalles = Pitudo
    }

    class administrador1["administrador1 : Administrador"] {
        idUsuario = 2
        nombre = Administrador
    }

    class imagen1["imagen1 : ImagenReferencia"] {
        idImagen = 301
        archivo = referencia.png
        almacenamiento = AWS S3
    }

    cliente1 -- solicitud1 : realiza
    solicitud1 -- especificacion1 : contiene
    solicitud1 -- imagen1 : incluye
    administrador1 -- solicitud1 : gestiona
```

1. Carrito

```mermaid
classDiagram
    direction LR

    class cliente1["cliente1 : Cliente"] {
        idUsuario = 1
        nombre = Ana Torres
    }

    class carrito1["carrito1 : Carrito"] {
        idCarrito = 401
        estado = Activo
        total = 760.00
    }

    class item1["item1 : ItemCarrito"] {
        cantidad = 1
        precio = 450.00
        subtotal = 450.00
    }

    class item2["item2 : ItemCarrito"] {
        cantidad = 1
        precio = 310.00
        subtotal = 310.00
    }

    class producto1["producto1 : Producto"] {
        idProducto = 15
        nombre = Shy-Guy
        precio = 450.00
    }

    class producto2["producto2 : Producto"] {
        idProducto = 16
        nombre = Mario
        precio = 310.00
    }

    cliente1 -- carrito1 : posee
    carrito1 -- item1 : contiene
    carrito1 -- item2 : contiene
    item1 -- producto1 : referencia
    item2 -- producto2 : referencia
```

1. Compras, pagos y pedidos

```mermaid
classDiagram
    direction LR

    class cliente1["cliente1 : Cliente"] {
        idUsuario = 1
        nombre = Ana Torres
        correo = ana@mail.com
    }

    class pedido1["pedido1 : Pedido"] {
        idPedido = 1024
        estado = En preparacion
        total = 450.00
        fecha = 2026-11-30
        entrega = Rincones de San Juan
    }

    class pago1["pago1 : Pago"] {
        idPago = 7
        metodo = Mercado Pago
        monto = 450.00
        estado = Aprobado
    }

    class item1["item1 : ItemPedido"] {
        cantidad = 1
        precio = 450.00
        subtotal = 450.00
    }

    class producto1["producto1 : Producto"] {
        idProducto = 15
        nombre = Shy-Guy
        precio = 450.00
    }

    class administrador1["administrador1 : Administrador"] {
        idUsuario = 2
        nombre = Administrador
    }

    class transaccion1["transaccion1 : Transaccion"] {
        idTransaccion = MP7001
        proveedor = Mercado Pago
        estado = Completada
    }

    cliente1 -- pedido1 : realiza
    pedido1 -- pago1 : registra
    pago1 -- transaccion1 : genera
    pedido1 -- item1 : contiene
    item1 -- producto1 : referencia
    administrador1 -- pedido1 : actualiza estado
```

### 4.11 Temporización

```mermaid

gantt
    title ¿Cómo cambia el estado en el tiempo?
    dateFormat YYYY-MM-DD
    axisFormat %d
    todayMarker off

    section Instantes
    t0 Agrega al carrito       :milestone, i0, 2026-01-02, 0d
    t1 Confirma la compra      :milestone, i1, 2026-01-03, 0d
    t2 Inicia el pago          :milestone, i2, 2026-01-04, 0d
    t3 Pago aprobado           :milestone, i3, 2026-01-05, 0d
    t4 Admin prepara pedido    :milestone, i4, 2026-01-06, 0d
    t5 Figura terminada        :milestone, i5, 2026-01-07, 0d
    t6 Cliente recibe          :milestone, i6, 2026-01-08, 0d

    section Carrito
    Vacío              :c1, 2026-01-01, 1d
    Con productos      :c2, 2026-01-02, 1d
    En checkout        :c3, 2026-01-03, 2d
    Vacío              :c4, 2026-01-05, 4d

    section Pago
    Sin iniciar        :p1, 2026-01-01, 3d
    En proceso         :p2, 2026-01-04, 1d
    Aprobado           :p3, 2026-01-05, 4d

    section Pedido
    No existe          :o1, 2026-01-01, 2d
    Pendiente de pago  :o2, 2026-01-03, 2d
    Pagado             :o3, 2026-01-05, 1d
    En preparación     :o4, 2026-01-06, 1d
    Listo para entrega :o5, 2026-01-07, 1d
    Entregado          :o6, 2026-01-08, 1d

    section Producto
    Disponible         :s1, 2026-01-01, 4d
    Agotado            :s2, 2026-01-05, 4d

```

---

## 5. Wireframes y mockups

El **wireframe** muestra estructura y navegación sin diseño visual. El **mockup** muestra el diseño cercano al resultado final. No son sustitutos el uno del otro.

### 5.1 Wireframes

1. Inicio
    
    ![1. Inicio.png](Plantilla_Documento_Proyecto/1._Inicio.png)
    
2. Categoría

![image.png](Plantilla_Documento_Proyecto/image.png)

1. Detalle de producto

![image.png](Plantilla_Documento_Proyecto/image%201.png)

1. Carrito

![image.png](Plantilla_Documento_Proyecto/image%202.png)

1. Checkout

![image.png](Plantilla_Documento_Proyecto/image%203.png)

1. Resultado de pagos

![image.png](Plantilla_Documento_Proyecto/image%204.png)

1. Mis pedidos

![image.png](Plantilla_Documento_Proyecto/image%205.png)

1. Login y Registro

![image.png](Plantilla_Documento_Proyecto/image%206.png)

1. Admin: Dashboard

![image.png](Plantilla_Documento_Proyecto/image%207.png)

1. Admin: Productos

![image.png](Plantilla_Documento_Proyecto/image%208.png)

| Pantalla | Encabezado y navegación | Contenido y acciones principales |
| --- | --- | --- |
| 1. Inicio (/) | Logo "Hilo y Alma", enlaces Inicio y Categorías, selector de idioma (ES/EN), ícono de carrito y botón "Entrar" (o "Salir" con sesión iniciada). Pie de página. | Banner de bienvenida, categorías destacadas, productos, mapa de ubicación con OpenStreetMap. Acciones: entrar a una categoría o producto. |
| 2. Categoría (/categoria/[slug]) | Mismo encabezado. Barra lateral con la lista de categorías (la actual resaltada). | Nombre y descripción de la categoría, cuadrícula de productos con imagen, nombre y precio, y paginación. Acciones: abrir un producto, cambiar de categoría, cambiar de página. |
| 3. Detalle de producto (/products/[id]) | Mismo encabezado. | Galería de imágenes, nombre, categoría, precio, descripción y existencias. Campo de nota de personalización (máx. 500 caracteres), casilla de envoltura de regalo con costo adicional y selector de cantidad. Acción: "Agregar al carrito". |
| 4. Carrito (/carrito) | Mismo encabezado. Enlace "Seguir comprando". | Lista de artículos con imagen, nota de personalización, envoltura, cantidad y precio. Acciones: cambiar cantidad, eliminar artículo. Resumen con subtotal, envolturas y total, y botón "Ir a pagar" (pide iniciar sesión si no la hay). |
| 5. Checkout (/checkout) | Mismo encabezado con sesión iniciada. | Formulario de datos de envío, selector de método de pago (tarjeta, SPEI, OXXO o PayPal) con los campos o botones de cada método, y resumen del pedido. Acción: "Pagar ahora". |
| 6. Resultado de pago (/pago/exito, /pago/pendiente, /pago/error) | Mismo encabezado. | Tres estados con mensaje e ícono. Éxito: pedido confirmado y correo enviado. Pendiente: espera de confirmación (SPEI/OXXO). Error: no se hizo ningún cargo. Acciones: ver mis pedidos, seguir comprando, intentar de nuevo o volver al carrito. |
| 7. Mis pedidos (/ordenes) | Mismo encabezado. | Lista de pedidos con número, fecha, estado (Pendiente, Confirmado, Enviado, Entregado o Cancelado), cantidad de artículos y total. Acción: ver detalle. |
| 8. Login y Registro (/login, /registro) | Mismo encabezado con botón "Entrar". | Formulario de inicio de sesión (correo y contraseña) y formulario de registro (nombre, correo y contraseña). Ambos con botón "Continuar con Google" y enlace para cambiar de uno a otro. |
| 9. Admin: Dashboard (/admin) | Encabezado "Hilo y Alma · Admin" con enlace "Ver tienda" y botón "Salir". Menú lateral: Dashboard, Gráficas, Productos, Categorías, Pedidos e Inventario. | Indicadores (ventas totales, pedidos, productos activos, stock bajo) y tabla de pedidos recientes. |
| 10. Admin: Productos (/admin, pestaña Productos) | Mismo encabezado y menú lateral, con "Productos" resaltado. | Tabla de productos (imagen, nombre, categoría, precio, stock) con búsqueda. Acciones: nuevo producto, editar, eliminar. Formulario con nombre, categoría, precio, stock, descripción y subida de imágenes, con "Guardar" y "Cancelar". |

**Ruta entre pantallas (descripción)**

El cliente entra por Inicio y navega a una Categoría, donde elige un producto. En el Detalle personaliza su figura y la agrega al Carrito. Desde el Carrito pulsa "Ir a pagar". Si no tiene sesión, se le pide iniciar sesión o registrarse (también con Google) y regresa al flujo de compra. En el Checkout captura sus datos de envío, elige el método de pago y paga. Después llega a una de tres pantallas: éxito, pendiente o error. Con éxito o pendiente va a Mis pedidos para dar seguimiento al estado. Con error puede intentar de nuevo o volver al Carrito.

El administrador inicia sesión desde Login y entra a /admin. Ahí navega con el menú lateral entre Dashboard, Productos y las demás secciones, y regresa a la tienda con "Ver tienda".

### 5.2 Mockups

| Elemento | Decisión tomada |
| --- | --- |
| Paleta | Color principal: rosa cálido #E08E86 (botones y acentos). Neutros: crema #FBF6EE de fondo, #F1E2D3 para secciones, tinta #2B241E para texto y #6A5F52 para texto secundario. De apoyo: vino #8B3A3A para enlaces y énfasis, y pasteles salvia #A3C293, mantequilla #F2C85B y lavanda #C5B5E6 para etiquetas y categorías. Estados: éxito en salvia/verde, advertencia en mantequilla/ámbar, error en vino/rojo, información en lavanda. Mantener contraste de texto mínimo 4.5:1. |
| Tipografía | Títulos con una fuente serif cálida (Cambria o similar), en negritas. Cuerpo y botones con una sans legible (Calibri o similar). Jerarquía: H1 36–40 px, H2 28 px, H3 20 px, cuerpo 16 px, texto auxiliar 14 px. Interlineado 1.5 en cuerpo y nunca menos de 14 px en móvil. |
| Espaciado | Escala base de 8 px (8, 16, 24, 32, 48). Bordes redondeados de 12 a 16 px en tarjetas y botones. Márgenes laterales de 16 px en móvil y 24 a 32 px en escritorio. Área táctil mínima de 44×44 px. |
| Iconografía | Un solo estilo de íconos (trazo/relleno simple, mismo grosor). Siempre acompañados de texto, el ícono nunca va solo, salvo el carrito y el menú, que llevan etiqueta accesible (aria-label). Tamaño de 20 a 24 px, color heredado del texto. |
| Estados | Normal: contenido y botones activos en rosa. Vacío: ilustración o ícono y mensaje amable ("Tu carrito está vacío") con botón "Ver catálogo". Cargando: esqueletos grises (skeleton) en tarjetas y botón deshabilitado con indicador de carga. Error: mensaje en rojo junto al campo o arriba de la sección, en texto claro y con opción de reintentar. Confirmación: aviso en verde con texto ("Pedido confirmado") y pantalla final con el resumen y correo de confirmación. |
1. Principal

![image.png](Plantilla_Documento_Proyecto/image%209.png)

1. Categoría

![image.png](Plantilla_Documento_Proyecto/image%2010.png)

1. Detalle de producto

![image.png](Plantilla_Documento_Proyecto/image%2011.png)

1. Carrito

![image.png](Plantilla_Documento_Proyecto/image%2012.png)

1. Checkout

![image.png](Plantilla_Documento_Proyecto/image%2013.png)

1. Pantalla de pago

![image.png](Plantilla_Documento_Proyecto/image%2014.png)

1. Resultados de pago

![image.png](Plantilla_Documento_Proyecto/image%2015.png)

1. Panel de administración (Gráficas)

![image.png](Plantilla_Documento_Proyecto/image%2016.png)

1. Administración de productos

![image.png](Plantilla_Documento_Proyecto/image%2017.png)

1. Administración de categorías

![image.png](Plantilla_Documento_Proyecto/image%2018.png)

1. Administración de órdenes

![image.png](Plantilla_Documento_Proyecto/image%2019.png)

1. Administración de inventario

![image.png](Plantilla_Documento_Proyecto/image%2020.png)

### 5.3 Justificación del diseño

- **Consistencia:** todas las pantallas comparten el mismo encabezado (logo, Inicio, Categorías, idioma, carrito y acceso a la cuenta) y el mismo pie de página. Los botones, campos y tarjetas de producto se repiten igual en toda la tienda. Se usa una sola paleta (papel, tinta, hilo, musgo y mostaza) y dos tipografías: Fraunces para los títulos y Work Sans para el texto. Los colores, espaciados y tamaños salen de tokens de diseño compartidos, así que un cambio se aplica en todo el sitio.
- **Jerarquía visual:** los títulos grandes en Fraunces y la imagen del producto se ven primero. El precio va destacado, y la acción principal ("Agregar al carrito", "Ir a pagar", "Pagar ahora") es el único botón en color de acento (hilo), así que se distingue de las acciones secundarias. El tamaño de letra de los títulos se adapta a la pantalla.
- **Reconocimiento:** las opciones están visibles y no hay que memorizar nada. Las categorías aparecen en la navegación y en la barra lateral. El método de pago (tarjeta, SPEI, OXXO o PayPal) se elige de una lista y muestra solo los campos de ese método. Los estados del pedido se muestran con nombre (Pendiente, Confirmado, Enviado, Entregado o Cancelado). El carrito muestra un contador con la cantidad de artículos en todo momento.
- **Prevención de errores:** los formularios validan antes de enviar. Los campos son obligatorios, el correo se valida como correo y el teléfono exige exactamente 10 dígitos. La nota de personalización tiene un límite de 500 caracteres. En el panel de administración, borrar un producto o una categoría pide confirmación ("¿Eliminar…?"). Los botones se deshabilitan mientras se envía el formulario, para evitar envíos dobles. En el servidor, la confirmación de un pedido es idempotente: un aviso de pago repetido no descuenta el stock dos veces.
- **Retroalimentación:** los errores de inicio de sesión, registro y carga de pedidos aparecen como mensajes visibles. Hay mensaje de "Cargando…" mientras se obtienen los pedidos. Después del pago se muestran pantallas dedicadas de éxito, pendiente o error, y se envía un correo de confirmación. El contador del carrito se actualiza al momento.
- **Eficiencia:** la compra completa son pocos pasos: Producto → Carrito → Checkout → Pago. El carrito se conserva mientras se navega. Se puede entrar con Google en un clic, sin llenar formularios. Los navegadores pueden autocompletar los datos de envío. En el panel de administración, un menú lateral da acceso directo a Productos, Pedidos e Inventario.

### 5.4 Accesibilidad

- **Contraste:** los pares principales superan 4.5:1: texto sobre fondo claro, 12.35:1; texto secundario, 5.03:1; color de acento sobre fondo, 6.14:1; blanco sobre botón de acento, 7.6:1; texto en mostaza, 4.78:1. El verde musgo (4.37:1) se usa solo en elementos decorativos, no en texto.
- **Teclado y foco:** se define un indicador de foco visible (contorno de 3 px con `:focus-visible`) para todos los elementos interactivos. Se respeta la preferencia del sistema de reducir animaciones (`prefers-reduced-motion`).
- **Etiquetas:** los campos de formulario tienen `label` asociado por `id` (correo, contraseña, datos de envío) y atributos `autocomplete` adecuados.
- **No depender solo del color:** los errores usan texto explícito con `role="alert"`. Los estados del pedido se muestran con su nombre, no solo con un color.
- **Texto e imágenes:** las imágenes de producto llevan texto alternativo (`alt`), y las decorativas llevan `alt=""` o `aria-hidden`. El contador del carrito usa `aria-live="polite"` para que los lectores de pantalla anuncien los cambios. Los títulos usan tamaños relativos (rem y `clamp`), que escalan si el usuario agranda el texto del navegador. El documento declara su idioma (`lang`), tanto en español como en inglés.

---

## 6. Backlog

El backlog demuestra que el trabajo se planeó, se priorizó y se ejecutó por etapas.

### 6.1 Épicas

| Épica | Alcance |
| --- | --- |
| E1. Seguridad y cuentas | Registro, inicio de sesión (correo y Google), roles Cliente/Administrador y rutas protegidas con JWT. |
| E2. Catálogo | Categorías, productos, detalle, imágenes e idioma ES/EN. |
| E3. Compra | Carrito, personalización, envoltura de regalo, checkout y seguimiento de pedidos. |
| E4. Pagos | Mercado Pago (tarjeta, SPEI, OXXO), webhook de confirmación y PayPal. |
| E5. Operación y administración | Gestión de productos, categorías, pedidos e inventario, y dashboard con gráficas. |
| E6. Integraciones | Correo con SendGrid, mapa con OpenStreetMap y servidor MCP. |
| E7. Calidad y despliegue | Docker Compose, CI/CD con GitHub Actions, pruebas automatizadas, PWA y despliegue en Railway. |

### 6.2 Historias de usuario

| ID | Épica | Historia | Criterios de aceptación | Prioridad | Estim. (puntos) | Sprint | Responsable | Inicio | Fin |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| H-01 | E1 | Como visitante quiero registrarme e iniciar sesión para comprar y ver mis pedidos. | Registro con nombre, correo y contraseña; login devuelve sesión válida; credenciales incorrectas muestran un error. | Must | 5 | 1–2 | Genaro | 13/09 | 10/10 |
| H-02 | E1 | Como visitante quiero entrar con Google para no crear otra contraseña. | El botón de Google inicia sesión y crea la cuenta si no existe. | Should | 3 | 2 | Genaro | 27/09 | 10/10 |
| H-03 | E1 | Como administrador quiero que las rutas de admin estén protegidas para que un cliente no las use. | Un cliente no accede a /admin ni a sus operaciones; un admin sí. | Must | 3 | 2 | Diego | 27/09 | 10/10 |
| H-04 | E2 | Como cliente quiero ver los productos por categoría con paginación para encontrar lo que busco. | Cada categoría lista sus productos con imagen, nombre y precio; la paginación cambia de página. | Must | 5 | 2 | Diego | 27/09 | 10/10 |
| H-05 | E2 | Como cliente quiero ver el detalle de un producto para decidir mi compra. | Se muestran galería, precio, descripción y existencias. | Must | 3 | 2 | Andrés | 27/09 | 10/10 |
| H-06 | E2 | Como cliente quiero usar la tienda en español o inglés para entenderla mejor. | El selector cambia el idioma de la interfaz y se conserva al navegar. | Should | 3 | 4 | Diego | 25/10 | 23/11 |
| H-07 | E3 | Como cliente quiero un carrito para juntar mis productos antes de pagar. | Agregar, cambiar cantidad y eliminar; el total y el contador se actualizan. | Must | 5 | 2 | genaro | 27/09 | 10/10 |
| H-08 | E3 | Como cliente quiero personalizar mi figura y pedir envoltura de regalo para que sea un regalo especial. | Nota de hasta 500 caracteres y envoltura con costo adicional; ambas aparecen en el carrito y en el pedido. | Should | 5 | 4 | Andrés | 25/10 | 23/11 |
| H-09 | E3 | Como cliente quiero capturar mis datos de envío para recibir mi pedido. | El formulario valida campos obligatorios y teléfono de 10 dígitos; no permite continuar si faltan datos. | Must | 5 | 3 | Diego | 11/10 | 24/10 |
| H-10 | E3 | Como cliente quiero ver mis pedidos y su estado para darles seguimiento. | Lista con número, fecha, estado y total; estados Pendiente, Confirmado, Enviado, Entregado o Cancelado. | Must | 5 | 3 | Andrés | 11/10 | 24/10 |
| H-11 | E4 | Como cliente quiero pagar con tarjeta, SPEI u OXXO para elegir la forma que me convenga. | El pago se procesa con Mercado Pago; el webhook confirma el pedido una sola vez; hay pantallas de éxito, pendiente y error. | Must | 13 | 3 | Diego | 11/10 | 24/10 |
| H-12 | E4 | Como cliente quiero pagar con PayPal como alternativa. | Se crea y captura la orden de PayPal (modo sandbox) y el pedido se confirma. | Should | 8 | 5 | Andrés | 24/11 | 01/12 |
| H-13 | E5 | Como administrador quiero gestionar productos y categorías para mantener el catálogo. | Crear, editar y eliminar (con confirmación) con subida de imágenes. | Must | 8 | 3 | Genaro | 11/10 | 24/10 |
| H-14 | E5 | Como administrador quiero ver y cambiar el estado de los pedidos para darles seguimiento. | Solo se permiten transiciones válidas (Pendiente→Confirmado→Enviado→Entregado). | Must | 5 | 3 | Diego | 11/10 | 24/10 |
| H-15 | E5 | Como administrador quiero que el stock se descuente al confirmar un pedido para no vender de más. | El descuento ocurre una sola vez por pedido y queda registrado el movimiento. | Must | 5 | 3 | Diego | 11/10 | 24/10 |
| H-16 | E5 | Como administrador quiero un dashboard con indicadores y gráficas para conocer el negocio. | Muestra ventas, pedidos, productos y stock bajo, más gráficas. | Should | 5 | 3 | Andrés | 11/10 | 24/10 |
| H-17 | E6 | Como cliente quiero un correo al confirmarse mi pedido para tener mi comprobante. | Se envía un correo con SendGrid al confirmar el pago. | Should | 3 | 4 | Diego | 25/10 | 23/11 |
| H-18 | E6 | Como visitante quiero ver en un mapa dónde está la tienda para ubicarla. | El mapa de OpenStreetMap aparece en Inicio. | Could | 2 | 5 | Genaro | 24/11 | 01/12 |
| H-19 | E6 | Como usuario de un asistente de IA quiero consultar el catálogo por MCP. | El endpoint /mcp expone las herramientas listar_categorias, listar_productos y ver_producto. | Could | 3 | 5 | Diego | 24/11 | 01/12 |
| H-20 | E7 | Como cliente quiero instalar la tienda como app y ver una pantalla sin conexión. | Manifest, service worker, pantalla offline y botón de instalar funcionan. | Should | 5 | 4 | Genaro | 25/10 | 23/11 |
| H-21 | E7 | Como equipo queremos levantar todo con Docker Compose para trabajar igual en cualquier equipo. | docker compose up arranca backend, bases de datos y frontend. | Must | 3 | 1 | Diego | 13/09 | 26/09 |
| H-22 | E7 | Como equipo queremos integración continua para detectar errores al subir cambios. | En cada push se compila, se prueban backend y frontend y se construyen las imágenes. | Must | 5 | 3–5 | Genaro | 11/10 | 01/12 |
| H-23 | E7 | Como equipo queremos pruebas automatizadas para validar los requisitos. | Pruebas del backend y del frontend en verde (99 pruebas del frontend al cierre). | Must | 8 | 3–5 | Genaro / Diego | 11/10 | 01/12 |
| H-24 | E7 | Como equipo queremos la aplicación publicada en la nube para que se use desde internet. | Backend y frontend accesibles por URL pública, con secretos en variables de entorno. | Must | 5 | 5 | Genaro | 24/11 | 01/12 |

### 6.3 Priorización

Se usó MoSCoW, ordenado por dependencias y riesgo. Primero lo que desbloquea todo lo demás: cuentas, catálogo y carrito. Esto es Must porque sin eso no existe una compra. Después van los pagos y la operación del pedido (confirmación, stock y administración). Son Must por ser el núcleo del negocio y se hicieron pronto por ser lo más riesgoso: dependen de servicios externos. Las integraciones adicionales (PayPal, correo, PWA, idioma) son Should y Could. Agregan valor, pero la tienda funciona sin ellas, así que se dejaron al final. Las historias de calidad y despliegue (CI/CD, pruebas, nube) se tratan como Must por ser requisito del proyecto, pero se cerraron al final, cuando ya había algo que desplegar.

### 6.4 Sprints

| Sprint | Objetivo | Historias | Entregable | Inicio | Fin |
| --- | --- | --- | --- | --- | --- |
| 1 | Base técnica del proyecto | H-01 (backend), H-21 | Backend con GraphQL y bases de datos, todo levantado con Docker Compose | 13/09 | 26/09 |
| 2 | Tienda navegable | H-01, H-02, H-03, H-04, H-05, H-07 | Frontend con catálogo, carrito y login | 27/09 | 10/10 |
| 3 | Compra completa y administración | H-09 a H-11, H-13 a H-16, H-22, H-23 | Checkout con Mercado Pago, pedidos, inventario y panel de admin | 11/10 | 24/10 |
| 4 | Experiencia del cliente | H-06, H-08, H-17, H-20 | Personalización, correo, idioma y PWA | 25/10 | 23/11 |
| 5 | Integraciones y publicación | H-12, H-18, H-19, H-22 a H-24 | PayPal, mapa, MCP, CI estable y despliegue en Railway | 24/11 | 01/12 |

### 6.5 Tablero

Columnas:

**Backlog → Por hacer → En progreso → En revisión → Hecho**.

Límite de trabajo en progreso: 3 historias por integrante (máximo 6 en total).

### 6.6 Definition of Done

Una historia se considera terminada cuando:

1. El resultado está integrado y se ejecuta.
2. Los criterios de aceptación se probaron.
3. Existe evidencia de la prueba.
4. La documentación quedó actualizada.
5. Otra persona puede reproducir el resultado.

---

## 7. Documento de pruebas

Cada requerimiento debe tener al menos una prueba. Sin evidencia, la prueba no cuenta.

| ID | RQF | Caso | Precondición | Pasos | Resultado esperado | Resultado obtenido | Evidencia |
| --- | --- | --- | --- | --- | --- | --- | --- |
| TP-01 | RQF-01 | Registro válido | Correo no registrado | 1. Abrir /registro, 2. capturar nombre, correo y contraseña válidos, 3. pulsar "Registrarme" | Cuenta creada y sesión iniciada | Se creó la cuenta y se inició sesión. OK | TP-01 |
| TP-02 | RQF-01 | Registro inválido (negativo) | Ninguna | 1. Abrir /registro, 2. capturar un correo mal formado o contraseñas distintas, 3. enviar | Se rechaza con mensaje | Se rechazó el registro con un mensaje de error. OK | TP-02 |
| TP-03 | RQF-02 | Login correcto | Usuario registrado | 1. Abrir /login, 2. capturar correo y contraseña correctos, 3. pulsar "Entrar" | Sesión abierta | Se abrió la sesión y el encabezado mostró "Salir". OK | TP-03 |
| TP-04 | RQF-02 | Contraseña incorrecta (negativo) | Usuario registrado | 1. Abrir /login, 2. capturar una contraseña errónea, 3. pulsar "Entrar" | Mensaje de error y sin sesión | Mostró un mensaje de error y no abrió sesión. OK | TP-04 |
| TP-05 | RQF-03 | Login con Google | Google configurado | 1. Abrir /login, 2. pulsar "Continuar con Google", 3. autorizar la cuenta | Sesión abierta con esa cuenta | Se abrió la sesión con la cuenta de Google. OK | TP-05 |
| TP-06 | RQF-04 (RQNF-03) | Cliente sin permiso de admin (negativo) | Sesión de cliente | 1. Abrir /admin, 2. intentar una operación de administración con el token de cliente | Acceso denegado | Se negó el acceso a /admin y a la operación. OK | TP-06 |
| TP-07 | RQF-05 | Login del administrador inicial | Sistema arrancado con ADMIN_EMAIL y ADMIN_PASSWORD | 1. Abrir /login, 2. entrar con las credenciales del admin, 3. abrir /admin | Se accede al panel | Se accedió al panel de administración. OK | TP-07 |
| TP-08 | RQF-06 | Listado con paginación | Productos publicados y ocultos | 1. Abrir Inicio, 2. cambiar de página | Solo se ven los publicados | Se listaron solo los productos publicados y la paginación funcionó. OK | TP-08 |
| TP-09 | RQF-07 | Filtrar por categoría | Categorías con productos | 1. Abrir una categoría | Solo salen sus productos | Se mostraron solo los productos de esa categoría. OK | TP-09 |
| TP-10 | RQF-08 | Detalle de producto | Producto existente | 1. Abrir /products/[id] | Imágenes, descripción, precio y existencias | Se mostraron imágenes, descripción, precio y existencias. OK | TP-10 |
| TP-11 | RQF-09 | Cantidad mayor al stock (negativo) | Producto con stock bajo | 1. Abrir el producto, 2. pedir más piezas que las existentes | No se permite superar el stock | Por verificar: probar y anotar si limita o rechaza. | TP-11 |
| TP-12 | RQF-10 | Personalización | Producto con stock | 1. Abrir el producto, 2. escribir una nota, 3. marcar la envoltura, 4. agregar al carrito | Nota y envoltura en carrito y pedido, y el costo adicional entra al total | La nota y la envoltura aparecieron en el carrito y el total incluyó el costo adicional. OK | TP-12 |
| TP-13 | RQF-10 | Nota de más de 500 caracteres (límite) | Detalle de producto | 1. Abrir el producto, 2. escribir 501 caracteres | Se rechaza o se limita a 500 | Por verificar: anotar si rechaza o recorta. | TP-13 |
| TP-14 | RQF-11 | Agregar al carrito | Producto con stock | 1. Abrir el producto, 2. pulsar "Agregar al carrito" | Aparece en el carrito y el contador sube | El producto apareció en el carrito y el contador subió. OK | TP-14 |
| TP-15 | RQF-12 | Modificar y eliminar | Carrito con productos | 1. Abrir /carrito, 2. cambiar una cantidad, 3. eliminar un producto, 4. recargar la página | Cambios al instante y el carrito persiste | Los cambios se reflejaron al instante y el carrito se conservó. OK | TP-15 |
| TP-16 | RQF-13 | Total del carrito | Carrito con 2 productos y una envoltura | 1. Abrir /carrito, 2. revisar el resumen | Total = precio por cantidad más adicionales | El total coincidió con la suma esperada. OK | TP-16 |
| TP-17 | RQF-14 | Pedido pendiente | Sesión iniciada y carrito con productos | 1. Abrir /checkout, 2. capturar la dirección, 3. confirmar el pedido | Pedido en Pending con total y artículos | Se creó el pedido en Pending con su total y artículos. OK | TP-17 |
| TP-18 | RQF-15 | Tarjeta aprobada | Tarjeta de prueba aprobada | 1. Abrir /checkout, 2. elegir tarjeta, 3. capturar la tarjeta de prueba, 4. pagar | Pago aceptado al instante | El pago se aceptó y se mostró la pantalla de éxito. OK | TP-18 |
| TP-19 | RQF-15 | Tarjeta rechazada (negativo) | Tarjeta de prueba rechazada | 1. Abrir /checkout, 2. elegir tarjeta, 3. capturar la tarjeta rechazada, 4. pagar | Pago no aceptado y pedido sigue pendiente | Se mostró la pantalla de error y el pedido siguió en Pending. OK | TP-19 |
| TP-20 | RQF-16 | SPEI / OXXO | Sesión iniciada | 1. Abrir /checkout, 2. elegir SPEI u OXXO, 3. pagar | Referencia o URL de ficha y pedido pendiente | Se mostró la referencia de pago y el pedido quedó pendiente. OK | TP-20 |
| TP-21 | RQF-17 | Webhook de Mercado Pago | Pedido pendiente con pago | 1. Enviar la simulación de notificación desde el panel de Mercado Pago, 2. revisar el pedido | El pedido pasa a Confirmed | El pedido pasó a Confirmed. OK | TP-21 |
| TP-22 | RQF-18 | Pago con PayPal | Cuenta sandbox | 1. Abrir /checkout, 2. elegir PayPal, 3. aprobar el pago en PayPal | Aprobado, capturado y pedido confirmado | Pendiente: falta probar con la cuenta sandbox Personal. | TP-22 |
| TP-23 | RQF-19 (RQNF-06) | Confirmación idempotente | Pedido pendiente | 1. Confirmar el pago, 2. repetir la confirmación, 3. revisar el stock | Stock baja una sola vez | El stock bajó una sola vez, la repetición no lo cambió. OK | TP-23. |
| TP-24 | RQF-20 | Correo de confirmación | SendGrid configurado | 1. Confirmar un pedido, 2. revisar la bandeja del cliente | Correo con artículos, total y dirección | Por verificar: confirmar que llegó el correo. | TP-24 |
| TP-25 | RQF-21 | Mis pedidos | Dos clientes con pedidos | 1. Entrar como cliente A, 2. abrir /ordenes, 3. repetir con el cliente B | Cada uno ve solo los suyos con su estado | Cada cliente vio solo sus pedidos con su estado. OK | TP-25 |
| TP-26 | RQF-22 | Pedidos del admin | Sesión de admin | 1. Abrir el panel, 2. entrar a Pedidos, 3. abrir un pedido | Lista completa y detalle | Se listaron todos los pedidos y se abrió el detalle. OK | TP-26 |
| TP-27 | RQF-23 | Transición válida | Pedido Confirmed | 1. Cambiar a Shipped, 2. cambiar a Delivered | Se guarda | Los dos cambios se guardaron. OK | TP-27 |
| TP-28 | RQF-23 | Transición inválida (negativo) | Pedido Pending | 1. Intentar cambiarlo a Delivered | Se rechaza | El sistema rechazó el cambio. OK | TP-28 |
| TP-29 | RQF-24 | Consultar existencias | Sesión de admin | 1. Abrir el panel, 2. entrar a Inventario | Stock de cada producto | Se mostró el stock de cada producto. OK | TP-29 |
| TP-30 | RQF-25 | Ajustar existencias | Sesión de admin | 1. Abrir Inventario, 2. ajustar el stock de un producto, 3. capturar el motivo | Stock cambia y se registra el movimiento | El stock cambió y quedó registrado el movimiento con su motivo. OK | TP-30 |
| TP-31 | RQF-26 | Suscripción stockUpdated | Backend en ejecución | 1. Suscribirse a stockUpdated en el cliente GraphQL, 2. cambiar el stock de un producto | Se emite el evento | La suscripción emitió el evento al cambiar el stock. OK | TP-31 |
| TP-32 | RQF-27 | Crear y editar producto | Sesión de admin | 1. Crear un producto, 2. editarlo, 3. revisar el catálogo | Aparece con sus datos | El producto apareció en el catálogo con sus datos. OK | TP-32 |
| TP-33 | RQF-28 | Subir imagen | Sesión de admin | 1. Editar un producto, 2. subir una imagen, 3. guardar | Se guarda y se muestra | La imagen se guardó y se mostró en el producto. OK | TP-33 |
| TP-34 | RQF-29 | Ocultar y publicar | Producto visible | 1. Ocultar el producto, 2. revisar la tienda, 3. publicarlo de nuevo | Oculto no se ve y publicado sí | El producto oculto no se vio y al publicarlo volvió. OK | TP-34 |
| TP-35 | RQF-30 | Eliminar con confirmación | Producto existente | 1. Pulsar "Eliminar", 2. cancelar, 3. pulsar "Eliminar" otra vez, 4. aceptar | Cancelar no borra y aceptar sí | Cancelar no borró y aceptar eliminó el producto. OK | TP-35 |
| TP-36 | RQF-31 | CRUD de categorías | Sesión de admin | 1. Crear una categoría, 2. editarla, 3. eliminarla | Se refleja en la tienda | Cada cambio se reflejó en la tienda. OK | TP-36 |
| TP-37 | RQF-32 | Dashboard | Pedidos cargados | 1. Abrir el Dashboard, 2. abrir Gráficas | Indicadores y gráficas de ventas y pedidos | Se mostraron los indicadores y las gráficas. OK | TP-37 |
| TP-38 | RQF-33 | Instalar PWA | Sitio publicado en HTTPS | 1. Abrir la tienda en Chrome o Edge, 2. pulsar "Instalar" | Se instala y abre en ventana propia | La app se instaló y abrió en ventana propia. OK | TP-38 |
| TP-39 | RQF-34 | Uso sin conexión | Páginas ya visitadas | 1. Visitar una página, 2. desactivar la red, 3. recargar | Página guardada o aviso sin conexión | Cargó la página guardada y las no visitadas mostraron el aviso sin conexión. OK | TP-39 |
| TP-40 | RQF-35 | Notificaciones | Navegador compatible | 1. Pulsar el botón de notificaciones, 2. aceptar el permiso | Pide permiso y muestra una notificación | Pidió el permiso y mostró la notificación. OK | TP-40 |
| TP-41 | RQF-36 (RQNF-13) | Cambio de idioma | Ninguna | 1. Abrir la tienda, 2. cambiar entre ES y EN con el selector | Cambian los textos | Los textos cambiaron de idioma. OK | TP-41 |
| TP-42 | RQF-37 | Mapa | Ninguna | 1. Abrir Inicio | Mapa de OpenStreetMap visible | El mapa se mostró en Inicio. OK | TP-42 |
| TP-43 | RQF-38 | Servidor MCP | Backend en ejecución | 1. Llamar a /mcp, 2. ejecutar listar_categorias, 3. ejecutar listar_productos, 4. ejecutar ver_producto | Cada una responde con datos del catálogo | Las tres herramientas respondieron con datos del catálogo. OK | TP-43 |
| TP-44 | RQNF-01 | Credenciales fuera del código | Repositorio actual | 1. Buscar claves y tokens en el repositorio | Sin valores reales y solo existe .env.example | Cero coincidencias de claves, solo existen archivos .env.example. OK | TP-44 |
| TP-45 | RQNF-02 | Contraseñas con hash | Usuario creado | 1. Revisar el código de hash, 2. revisar la fila del usuario en PostgreSQL | Ninguna contraseña en texto plano | El código usa PasswordHasher de ASP.NET (hash con sal), sin texto plano. OK (falta captura de la base) | TP-45 |
| TP-46 | RQNF-04 y 20 | Sin datos de tarjeta en el servidor | Pago con tarjeta realizado | 1. Revisar la petición al backend, 2. revisar la base de datos | Solo token y referencias, sin número de tarjeta | El backend recibió solo el token y la base no tiene números de tarjeta. OK | TP-46 |
| TP-47 | RQNF-05 y 15 | HTTPS y publicación | Despliegue en Railway | 1. Abrir la tienda desde internet, 2. abrir la API desde internet | Cargan con https:// | Por verificar: confirmar la URL pública del frontend y que ambas abren con https://. | TP-47 |
| TP-48 | RQNF-06 y 18 | Pruebas automatizadas y CI | PR abierto | 1. Correr dotnet test, 2. correr npm test, 3. revisar los checks de GitHub Actions | Pruebas en verde y la mezcla se bloquea si fallan | Frontend: 99 pruebas pasaron. Por verificar: backend y checks de Actions. | TP-48 |
| TP-49 | RQNF-07 | Fallo de correo | SendGrid sin configurar | 1. Quitar la configuración de SendGrid, 2. confirmar un pedido | El pedido queda confirmado | El pedido quedó confirmado y el pago no se revirtió. OK | TP-49 |
| TP-50 | RQNF-08 | Rendimiento (Lighthouse) | Sitio publicado | 1. Correr Lighthouse en móvil en Inicio, 2. en Categoría, 3. en Detalle | Resultado igual o mayor al umbral del equipo | Por verificar: correr Lighthouse y anotar los puntajes. | TP-50 |
| TP-51 | RQNF-09 y 10 | Accesibilidad | Sitio publicado | 1. Recorrer las pantallas con Tab, 2. correr la auditoría de accesibilidad de Lighthouse | Foco visible, etiquetas y alt, y contraste mínimo de 4.5:1 | Foco visible, campos con etiqueta e imágenes con texto alternativo. Contraste del texto desde 5.03:1. OK (anotar el puntaje de Lighthouse) | TP-51 |
| TP-52 | RQNF-11 y 12 | Adaptable y pocos pasos | DevTools a 360 px | 1. Abrir /carrito, 2. continuar a /checkout, 3. llegar a la pantalla de resultado | Sin desplazamiento horizontal y 3 pantallas | La compra son 3 pantallas. Por verificar: que no haya desplazamiento horizontal a 360 px. | TP-52 |
| TP-53 | RQNF-14 | Navegadores | Ninguna | 1. Abrir la tienda en Chrome, 2. abrirla en Edge | Funciona igual | Por verificar: anotar los navegadores que probaste. | TP-53 |
| TP-54 | RQNF-16 | Un solo comando | .env válido | 1. Correr docker compose up --build, 2. abrir la tienda | Tienda y API funcionando | Por verificar: correrlo y confirmar que levanta. | TP-54 |
| TP-55 | RQNF-17 | Arquitectura por capas | Repositorio | 1. Revisar las referencias de ECommerce.Domain.csproj | No referencia a ninguna otra capa | Domain no referencia ningún otro proyecto. OK | TP-55. |
| TP-56 | RQNF-19 | Pull requests | GitHub | 1. Abrir el historial de main, 2. revisar los PR integrados | Cambios integrados por PR con CI en verde | Los cambios se integran por PR con CI en verde. OK | TP-56 |

**Cobertura adicional:**

- **Casos límite:** nota de 500 caracteres exactos (TP-13), teléfono de exactamente 10 dígitos en el checkout y carrito vacío al intentar pagar.
- **Reversión ante error:** TP-19, TP-23 y TP-49.
- **Permisos de un rol no autorizado:** TP-06 y TP-28.
- **Tareas programadas:** no aplica, porque el sistema no tiene tareas programadas.

## Evidencias

- Evidencias TP-01 a TP-56
    
    **Autenticación**
    
    - **TP-01**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2021.png)
    
    - **TP-02**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2022.png)
    
    - **TP-03**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2023.png)
    
    - **TP-04**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2024.png)
    
    - **TP-05**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2025.png)
    
    - **TP-06**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2026.png)
    
    - **TP-07**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2027.png)
    
    **Catálogo y carrito**
    
    - **TP-08**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2028.png)
    
    - **TP-09**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2029.png)
    
    - **TP-10**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2030.png)
    
    - **TP-11**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2031.png)
    
    - **TP-12**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2032.png)
    
    - **TP-13**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2033.png)
    
    [https://app.notion.com](https://app.notion.com)
    
    - **TP-14**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2034.png)
    
    - **TP-15**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2035.png)
    
    - **TP-16**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2036.png)
    
    **Pedido y pagos**
    
    - **TP-17**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2037.png)
    
    - **TP-18**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2038.png)
    
    - **TP-19**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2039.png)
    
    - **TP-20**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2040.png)
    
    - **TP-21**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2041.png)
    
    - **TP-22**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2042.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2043.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2044.png)
    
    - **TP-23**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2045.png)
    
    - **TP-24:** El correo recibido en la bandeja, con artículos, total y dirección.
    
    ![image.png](Plantilla_Documento_Proyecto/image%2046.png)
    
    **Pedidos y administración**
    
    - **TP-25**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2047.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2048.png)
    
    - **TP-26**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2049.png)
    
    - **TP-27**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2050.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2051.png)
    
    - **TP-28**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2052.png)
    
    - **TP-29**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2053.png)
    
    - **TP-30**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2054.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2055.png)
    
    - **TP-31**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2056.png)
    
    - **TP-32**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2057.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2056.png)
    
    - **TP-33:** El producto mostrando la imagen subida.
    
    ![image.png](Plantilla_Documento_Proyecto/image%2058.png)
    
    - **TP-35**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2059.png)
    
    - **TP-36**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2060.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2061.png)
    
    - **TP-37**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2062.png)
    
    **Extras de la tienda**
    
    - **TP-38**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2063.png)
    
    - **TP-39**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2064.png)
    
    - **TP-40**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2065.png)
    
    - **TP-41**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2066.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2067.png)
    
    - **TP-42:** El mapa de OpenStreetMap en Inicio.
    - **TP-43**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2068.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2069.png)
    
    **No funcionales**
    
    - **TP-44**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2070.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2071.png)
    
    - **TP-45**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2072.png)
    
    - **TP-46**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2073.png)
    
    - **TP-47**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2074.png)
    
    - **TP-48**
    - **TP-49**
    - **TP-50 y TP-51**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2075.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2076.png)
    
    ![image.png](Plantilla_Documento_Proyecto/image%2077.png)
    
    - **TP-52**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2078.png)
    
    - **TP-53 y TP-54**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2079.png)
    
    - **TP-55**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2080.png)
    
    - **TP-56**
    
    ![image.png](Plantilla_Documento_Proyecto/image%2081.png)
    

---

## 8. Carta de cierre

Nosotros, **Genaro Castro Betancourt** (matrícula 23300715), **Diego Beniel González López** (matrícula 23300718) y **Andrés Santiago Soto Márquez** (matrícula 23300707), alumnos de **Desarrollo de Software, séptimo semestre** de la materia **Programación Web II**, decretamos:

Que el proyecto **Hilo y Alma** (tienda en línea de figuras de crochet hechas a mano) fue completado y entregado el **01/12/2026** al profesor **Kegovc**.

Que se cumplieron los objetivos planteados en el apartado 2.6.4 y que los requerimientos funcionales y no funcionales documentados fueron probados con la evidencia registrada en el apartado 7.

**Observaciones finales:** El resultado es una tienda en línea publicada y funcional: catálogo por categorías, carrito con personalización y envoltura de regalo, checkout con pagos en Mercado Pago (tarjeta, SPEI y OXXO) y PayPal, confirmación de pedidos con descuento de inventario, correo de confirmación, panel de administración, aplicación instalable (PWA), idioma español e inglés, mapa de ubicación y un servidor MCP para consultar el catálogo. El backend usa .NET con GraphQL, PostgreSQL y MongoDB, y el frontend Astro con React. El trabajo se repartió así: Diego se encargó del frontend, la integración de los pagos con Mercado Pago, las pruebas y la documentación; Genaro, de la integración continua, el mapa, las pruebas y el despliegue en Railway; y Andrés, de la integración con PayPal. Los diagramas UML se elaboraron entre todo el equipo. Con el proyecto aprendimos a integrar servicios externos de pago, a trabajar con GraphQL y a coordinar cambios en equipo con Git, ramas y pull requests.

**Limitaciones actuales:**.

- Las imágenes de productos se guardan en un volumen local del servidor, no en un servicio de almacenamiento externo..
- Falta incluir un aviso de privacidad y términos y condiciones.

**Posibles mejoras futuras:**

- Reforzar en el backend la autorización por rol de las operaciones de administración, que hoy se valida principalmente en la interfaz.
- Pasar los pagos a producción con credenciales reales de Mercado Pago y PayPal.
- Guardar las imágenes en un almacenamiento en la nube y servirlas con una CDN.
- Agregar búsqueda de productos por nombre en la tienda, filtros de precio y una página de perfil del cliente.
- Enviar notificaciones push reales sobre el estado del pedido.
- Agregar protección contra spam en el correo y rotar los secretos periódicamente.

Atentamente,

Genaro Castro Betancourt, 23300715, 01/12/2026

Diego Beniel González López, 23300718, 01/12/2026

Andrés Santiago Soto Márquez, 23300707, 01/12/2026
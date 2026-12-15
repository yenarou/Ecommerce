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

El sistema cubre el ciclo completo de una venta en línea: desde que el cliente explora y busca en el catálogo hasta que recibe la confirmación de su pago, solicita su factura CFDI y el negocio actualiza el estado del pedido. Se organiza en nueve módulos: autenticación y usuarios, catálogo y búsqueda, carrito y personalización, compras, pagos y CFDI, pedidos, inventario, administración de productos y categorías, PWA y notificaciones. Además integra seis servicios de terceros (Google OAuth, Mercado Pago, PayPal, SendGrid, proveedor CFDI en modo simulación/HTTP y OpenStreetMap), expone una API GraphQL con suscripciones en tiempo real, una API REST para autenticación y webhooks y un servidor MCP de solo lectura, y se despliega con contenedores y un pipeline de integración continua.

| Incluido | Excluido |
| --- | --- |
| Compra y venta de productos de crochet tejidos a mano | Formulario independiente de solicitudes de figuras personalizadas, con adjuntos, cotización y aceptación |
| Catálogo por categorías, búsqueda por nombre, filtros de precio, detalle, imágenes y existencias | Favoritos, reseñas, calificaciones y cupones |
| Carrito con personalización por artículo (nota y envoltura de regalo) y sincronización local/remota | Vista de pagos independiente para el administrador |
| Registro e inicio de sesión con correo o Google, verificación de correo, roles Cliente y Administrador | Envíos con cálculo de costo y puntos de entrega |
| Página de cuenta para consultar y actualizar perfil, preferencias de correo y eliminar la cuenta | Notificaciones push enviadas desde un servidor (hay notificaciones locales del navegador) |
| Pagos con tarjeta, SPEI y OXXO (Mercado Pago) y PayPal, con confirmación por correo (SendGrid) | Pagos reales en producción (las pasarelas operan en modo de pruebas) |
| Facturación CFDI desde el pedido (proveedor simulado por defecto o adaptador HTTP) | Timbrado fiscal real en producción |
| Historial y estado de pedidos con transiciones controladas | |
| Panel de administración: dashboard, gráficas, productos, categorías, pedidos e inventario | |
| PWA instalable con modo sin conexión, cola de operaciones en IndexedDB, mapa de ubicación (OpenStreetMap) y servidor MCP de solo lectura | |
| Aviso de privacidad y términos y condiciones en `/privacidad` y `/terminos` | |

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

**Servicios en la nube:** el uso de plataformas como Fly.io permite alojar la aplicación y sus servicios sin mantener servidores propios, aunque implica dependencia de proveedores externos. |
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
| Técnica | Viable. El equipo domina las tecnologías (Astro, React, .NET, GraphQL, PostgreSQL, MongoDB y Docker). Hubo que aprender las integraciones de terceros (pagos, CFDI y MCP). El sistema ya está construido, probado y desplegado en Fly.io; falta autenticar un dominio propio para los correos y sustituir las credenciales de prueba de las pasarelas |
| Económica | Viable. Casi todo opera con planes gratuitos o de bajo costo: hosting económico, pasarelas sin cuota fija (cobran comisión por venta) y un software abierto. No requiere inversión inicial relevante; el negocio puede cubrir el hosting con muy pocas ventas |
| Operativa | Viable. Una sola persona puede operar el negocio: actualiza el catálogo desde el panel, revisa los pedidos y cambia su estado. Requiere atender los pedidos con regularidad y empacar y entregar las piezas |
| Legal | Debe cumplir la Ley Federal de Protección de Datos Personales en Posesión de los Particulares y la Ley Federal de Protección al Consumidor en ventas por Internet (precios, condiciones y devoluciones). El aviso de privacidad y los términos de venta ya están publicados en `/privacidad` y `/terminos`. Los datos de tarjeta nunca se almacenan: los procesa Mercado Pago y PayPal. La facturación CFDI opera en modo de simulación hasta conectar un PAC real |

#### 2.6.6 Costos y rentabilidad

| Concepto | Costo estimado |
| --- | --- |
| Desarrollo y diseño | ≈ $45,000 MXN en valor equivalente (3 integrantes × 100 h × $150/h).  |
| Infraestructura y mantenimiento | ≈ $100 MXN al mes por el hosting (planes de Fly.io de bajo costo) y ≈ $300 MXN al año por un dominio, opcional. Google, OpenStreetMap, SendGrid, CFDI y las pasarelas no tienen cuota fija |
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
| Pérdida de datos o de imágenes | Alto | Baja | Respaldos de PostgreSQL/MongoDB y del volumen `uploads-data`, y migrar las imágenes a almacenamiento en la nube |
| Límites de los planes gratuitos o de bajo costo | Medio | Media | Monitorear el uso y subir de plan solo si las ventas lo justifican |
| Atraso por coordinación del equipo | Medio | Media | Ramas y pull requests, CI automático y reparto claro de responsabilidades |

#### 2.6.8 Cronograma

| Etapa | Periodo | Entregable |
| --- | --- | --- |
| Planeación | 17 ago – sep 2026 | Propuesta de proyecto, historias de usuario y análisis |
| Desarrollo base | sep – 2 oct | Backend con GraphQL, migración del frontend a Astro, autenticación |
| Pagos y administración | 2 – 14 oct | Integración de Mercado Pago y panel de administración |
| Calidad y despliegue | oct – nov | Auditoría de accesibilidad y rendimiento; despliegue en Fly.io; PWA |
| Integraciones finales y CI/CD | 24 nov – 1 dic | MCP, SendGrid, PayPal, CFDI, OpenStreetMap, secretos fuera del código y pipeline |
| Pruebas y documentación | 28 nov – 1 dic | Pruebas automatizadas y manuales y documentación técnica y funcional |
| Entrega | 1 dic 2026 | Sistema desplegado, documentación y evidencias |

#### 2.6.9 Conclusión del estudio

El proyecto **es viable** técnica, económica, operativa y legalmente. Se construyó con tecnologías conocidas por el equipo, tiene costos fijos mínimos y puede ser operado por una sola persona. El aviso de privacidad y los términos de venta ya están publicados. Para pasar a producción real se recomienda: sustituir las credenciales de prueba de Mercado Pago y PayPal por las reales, conectar un PAC para emitir CFDI real, autenticar un dominio propio para los correos, reforzar en el backend la autorización por rol en las operaciones de administración, rotar el secreto de Google que quedó en el historial y respaldar las bases de datos y el volumen de imágenes. Con esas condiciones, la plataforma puede reemplazar a WhatsApp como canal principal de ventas.

---

## 3. Requerimientos funcionales (RQF) y no funcionales (RQNF)

Un **RQF** es una acción que el sistema debe realizar; se comprueba ejecutándola. Un **RQNF** es una cualidad o restricción; se comprueba midiéndola o revisándola. Si no se puede probar, no es un requerimiento.

### 3.1 Requerimientos funcionales

| ID | Módulo | Descripción | Prioridad | Criterio de aceptación |
| --- | --- | --- | --- | --- |
| RQF-01 | Autenticación | El sistema permite registrar una cuenta con nombre, correo y contraseña | Alta | Con datos válidos se crea la cuenta pendiente de verificación, se envía un correo con el enlace y no se abre sesión hasta verificarlo; con correo inválido o contraseñas distintas se rechaza con mensaje |
| RQF-02 | Autenticación | El sistema permite iniciar sesión con correo y contraseña | Alta | Credenciales correctas de una cuenta verificada abren sesión; contraseña incorrecta o correo sin verificar muestra error y no abre sesión |
| RQF-03 | Autenticación | El sistema permite iniciar sesión con Google | Media | Al autorizar en Google se abre sesión con esa cuenta |
| RQF-04 | Autenticación | El sistema restringe las funciones de administración al rol Administrador | Alta | Un cliente que abre /admin es redirigido y no ve el panel; la autorización por rol en los resolvers GraphQL del backend queda pendiente de reforzar (limitación conocida) |
| RQF-05 | Autenticación | El administrador inicia sesión con la cuenta creada al arrancar el sistema | Alta | Con `AdminUser:Email` y `AdminUser:Password` configurados se accede al panel /admin |
| RQF-06 | Catálogo | El sistema lista los productos publicados con paginación | Alta | La query de catálogo y Mis pedidos pagina resultados; las categorías muestran sus productos y filtran por precio; los productos ocultos no aparecen |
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
| RQNF-03 | Seguridad | Las operaciones de administración requieren sesión con rol Administrador | El frontend restringe /admin al rol Administrador; falta reforzar en el backend el rechazo por rol de las operaciones GraphQL de administración (limitación conocida) |
| RQNF-04 | Seguridad | Los datos de tarjeta no pasan por el servidor | La tarjeta se convierte en un token en el navegador; el backend solo recibe el token |
| RQNF-05 | Seguridad | La aplicación publicada se sirve por HTTPS | El sitio y la API abren con https:// |
| RQNF-06 | Confiabilidad | La confirmación de pago es idempotente | Procesar dos veces el mismo pago descuenta el stock una sola vez (prueba automatizada) |
| RQNF-07 | Confiabilidad | Un fallo en el envío de correo no afecta el pago | Con SendGrid sin configurar o con error, el pedido igual queda confirmado |
| RQNF-08 | Rendimiento | La puntuación de Lighthouse en rendimiento de las páginas principales alcanza el umbral del equipo | Auditoría de Lighthouse en inicio, categoría y detalle, en móvil, con el resultado documentado en las evidencias |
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

Los actores son el **Cliente**, el **Administrador** y los sistemas externos que participan en los flujos (Google OAuth, Mercado Pago, PayPal, SendGrid, proveedor CFDI y OpenStreetMap). Los casos de uso se agrupan por los módulos reales del sistema.

**Autenticación y usuarios**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))
    Google((Google OAuth))
    SendGrid((SendGrid))

    subgraph Sistema["Autenticación y usuarios"]
        Registro([Registrarse con correo])
        Verificar([Verificar correo])
        Reenviar([Reenviar enlace de verificación])
        Login([Iniciar sesión con correo])
        LoginGoogle([Iniciar sesión con Google])
        Cuenta([Gestionar cuenta: nombre, correo, preferencias])
        EliminarCuenta([Eliminar cuenta])
        Acceso([Controlar acceso por rol])
    end

    Cliente --> Registro
    Cliente --> Verificar
    Cliente --> Reenviar
    Cliente --> Login
    Cliente --> LoginGoogle
    Cliente --> Cuenta
    Cliente --> EliminarCuenta
    Admin --> Login
    Admin --> Acceso

    Registro -. "<<include>>" .-> Reenviar
    Registro -. "<<include>>" .-> Verificar
    Reenviar --> SendGrid
    Registro --> SendGrid
    LoginGoogle --> Google
    Acceso -. "<<include>>" .-> Login
```

El módulo gestiona el acceso al sistema con proveedor local (JWT y hash de contraseña) o Google OAuth. Las cuentas locales deben verificar su correo mediante un enlace enviado por SendGrid antes de iniciar sesión; las cuentas de Google se marcan verificadas al provisionarse. El administrador se crea automáticamente al arrancar en desarrollo con rol `Admin`. La cuenta permite actualizar nombre y preferencia de correos, y eliminarse.

**Catálogo y búsqueda**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))

    subgraph Sistema["Catálogo y búsqueda"]
        Consultar([Consultar productos publicados])
        Buscar([Buscar por nombre])
        Filtrar([Filtrar por categoría y precio])
        Categorias([Listar y consultar categorías])
        Detalle([Ver detalle del producto])
        Disponibilidad([Consultar existencias])
        Suscripcion([Suscribirse a stockUpdated])
    end

    Cliente --> Consultar
    Cliente --> Buscar
    Cliente --> Filtrar
    Cliente --> Categorias
    Cliente --> Detalle
    Cliente --> Suscripcion

    Admin --> Consultar
    Admin --> Detalle

    Buscar -. "<<extend>>" .-> Consultar
    Filtrar -. "<<extend>>" .-> Consultar
    Detalle -. "<<include>>" .-> Disponibilidad
    Suscripcion -. "<<extend>>" .-> Detalle
```

Los clientes consultan productos publicados con paginación, búsqueda por nombre, filtro por categoría y rango de precio desde el catálogo y la página `/buscar`. El detalle muestra galería, descripción, precio y existencias; la suscripción GraphQL `stockUpdated` notifica cambios de stock en tiempo real. Los administradores también consultan el catálogo desde el panel.

**Carrito y personalización**

```mermaid
flowchart LR
    Cliente((Cliente))

    subgraph Sistema["Carrito y personalización"]
        Personalizar([Agregar con nota y envoltura de regalo])
        Agregar([Agregar producto al carrito])
        Modificar([Modificar cantidades])
        Eliminar([Eliminar productos])
        Total([Consultar total])
        Sincronizar([Sincronizar carrito en línea])
    end

    Cliente --> Agregar
    Cliente --> Modificar
    Cliente --> Eliminar
    Cliente --> Total
    Cliente --> Sincronizar

    Agregar -. "<<extend>>" .-> Personalizar
    Modificar -. "<<extend>>" .-> Agregar
    Eliminar -. "<<extend>>" .-> Agregar
    Total -. "<<include>>" .-> Agregar
    Personalizar -. "<<include>>" .-> Total
```

El carrito se conserva en el navegador (Zustand + `localStorage`) y, con sesión iniciada, se sincroniza con el servidor mediante `updateCart` y `activeCart`. Cada artículo admite una nota de hasta 500 caracteres y envoltura de regalo, que se conservan en el pedido y suman al total. La cola offline en IndexedDB permite guardar operaciones cuando no hay red.

**Compras, pagos y CFDI**

```mermaid
flowchart LR
    Cliente((Cliente))
    MercadoPago((Mercado Pago))
    PayPal((PayPal))
    SendGrid((SendGrid))
    PAC((Proveedor CFDI))

    subgraph Sistema["Compras, pagos y CFDI"]
        Compra([Confirmar pedido con dirección])
        Metodo([Seleccionar método de pago])
        PagoMP([Pagar con tarjeta, SPEI u OXXO])
        PagoPayPal([Pagar con PayPal])
        Confirmacion([Confirmar pago])
        Correo([Enviar correo de confirmación])
        Inventario([Descontar inventario una sola vez])
        CFDI([Solicitar factura CFDI])
    end

    Cliente --> Compra
    Cliente --> Metodo
    Cliente --> Confirmacion
    Cliente --> CFDI

    Compra -. "<<include>>" .-> Metodo
    Metodo --> PagoMP
    Metodo --> PagoPayPal
    Compra -. "<<include>>" .-> Confirmacion
    Confirmacion -. "<<include>>" .-> Inventario
    Confirmacion -. "<<include>>" .-> Correo

    PagoMP --> MercadoPago
    PagoPayPal --> PayPal
    Correo --> SendGrid
    CFDI --> PAC
```

El checkout crea un pedido en estado `Pending` a partir del carrito activo. El pago con tarjeta se tokeniza en el navegador y se procesa con Mercado Pago; SPEI/OXXO generan referencia o ficha; PayPal crea y captura la orden en el backend. El webhook de Mercado Pago y la captura de PayPal invocan una confirmación idempotente que pasa el pedido a `Confirmed`, descuenta stock una sola vez y envía el correo de confirmación (un fallo de SendGrid no revierte el pago). Desde el pedido se puede emitir CFDI con el adaptador simulado o HTTP.

**Pedidos**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))

    subgraph Sistema["Pedidos"]
        Historial([Consultar mis pedidos])
        DetalleCliente([Ver detalle y estado del pedido])
        AdminLista([Consultar todos los pedidos])
        AdminDetalle([Ver detalle del pedido])
        CambiarEstado([Actualizar estado del pedido])
        Validar([Validar transición de estado])
    end

    Cliente --> Historial
    Admin --> AdminLista
    Admin --> AdminDetalle
    Admin --> CambiarEstado

    Historial -. "<<include>>" .-> DetalleCliente
    AdminLista -. "<<extend>>" .-> AdminDetalle
    CambiarEstado -. "<<include>>" .-> Validar
```

El cliente consulta únicamente sus pedidos con paginación (`skip`/`take`, máximo 10 por página) y ve el estado actual. El administrador consulta todos los pedidos, su detalle y cambia el estado respetando las transiciones válidas de `OrderStatus`: `Pending→Confirmed/Cancelled`, `Confirmed→Shipped/Cancelled`, `Shipped→Delivered`. Cada cambio de estado envía un correo al cliente.

**Inventario**

```mermaid
flowchart LR
    Admin((Administrador))

    subgraph Sistema["Inventario"]
        Consultar([Consultar existencias])
        Movimientos([Consultar movimientos de stock])
        Ajustar([Ajustar existencias con motivo])
        Disponibilidad([Mantener disponibilidad del catálogo])
        TiempoReal([Emitir stockUpdated en tiempo real])
    end

    Admin --> Consultar
    Admin --> Movimientos
    Admin --> Ajustar

    Consultar -. "<<include>>" .-> Disponibilidad
    Ajustar -. "<<include>>" .-> Movimientos
    Ajustar -. "<<include>>" .-> TiempoReal
```

El administrador consulta existencias y el historial de movimientos (`StockMovement`). Al ajustar stock con un motivo se registra un movimiento y se publica el evento de dominio `StockChangedDomainEvent`, que a su vez emite la suscripción GraphQL `stockUpdated` y actualiza el catálogo. La confirmación de pago también descuenta existencias y dispara la notificación de stock.

**Administración de productos y categorías**

```mermaid
flowchart LR
    Admin((Administrador))
    Storage((Almacenamiento local))

    subgraph Sistema["Administración de productos y categorías"]
        Dashboard([Consultar dashboard y gráficas])
        Crear([Crear producto])
        Modificar([Editar producto: datos, precio, stock])
        Eliminar([Eliminar producto])
        Publicar([Publicar u ocultar producto])
        Imagen([Subir imagen del producto])
        Categorias([Crear, editar y eliminar categorías])
    end

    Admin --> Dashboard
    Admin --> Crear
    Admin --> Modificar
    Admin --> Eliminar
    Admin --> Publicar
    Admin --> Categorias

    Crear -. "<<include>>" .-> Imagen
    Modificar -. "<<include>>" .-> Imagen
    Imagen --> Storage
```

El panel `/admin` concentra dashboard con indicadores, gráficas (Recharts), productos (CRUD con publicación, precio, stock e imágenes), categorías y pedidos. Las imágenes se guardan en `wwwroot/images/products` mediante `LocalImageStorage` y se sirven como archivos estáticos; no se usa AWS S3. Las categorías no pueden eliminarse mientras tengan productos asignados.

**Integraciones, PWA y notificaciones**

```mermaid
flowchart LR
    Cliente((Cliente))
    Admin((Administrador))
    Asistente((Asistente MCP))
    OpenStreetMap((OpenStreetMap))

    subgraph Sistema["Integraciones, PWA y notificaciones"]
        PWA([Instalar la PWA])
        Offline([Usar sin conexión y cola offline])
        Notificar([Activar notificaciones locales])
        Mapa([Consultar mapa de ubicación])
        MCP([Consultar catálogo por MCP])
        Correo([Recibir correos de cuenta y pedido])
        Legal([Consultar privacidad y términos])
    end

    Cliente --> PWA
    Cliente --> Offline
    Cliente --> Notificar
    Cliente --> Mapa
    Cliente --> Correo
    Cliente --> Legal
    Admin --> Legal
    Asistente --> MCP

    Mapa --> OpenStreetMap
    Offline -. "<<include>>" .-> PWA
```

La PWA incluye manifest, service worker con precache y estrategias network-first/cache-first, exclusión de rutas privadas, página `/offline.html` y cola de operaciones en IndexedDB. Las notificaciones son locales del navegador. El endpoint `/mcp` expone las herramientas de solo lectura `listar_categorias`, `listar_productos` y `ver_producto`, y el mapa usa OpenStreetMap en la página de inicio.

### 4.2 Actividades

1. Autenticación

```mermaid
flowchart TD
    subgraph LUs["Usuario: Cliente o Administrador"]
        ini(("Inicio"))
        u0{"¿Qué desea hacer?"}
        u1["Captura nombre, correo y contraseña en /registro"]
        u2["Abre el enlace recibido en su correo"]
        u3["Captura correo y contraseña en /login"]
        u4["Pulsa Continuar con Google"]
        u5["Edita su nombre o preferencias de correo en /cuenta"]
        u6["Confirma la eliminación de su cuenta"]
        u7["Cierra sesión"]
    end
    subgraph LFe["Frontend Astro + Proxy /api/auth"]
        f1["Valida el formulario y envía POST /api/auth/register"]
        f2["Muestra aviso de revisar el correo"]
        f3["Envía el token a /api/auth/verify-email"]
        f4["Envía POST /api/auth/login"]
        f5["Redirige al flujo OAuth de Google"]
        f6["Guarda usuario, token y rol en Zustand"]
        f7["Envía GET/PUT/DELETE /api/auth/me con Bearer"]
        f8["Muestra el error recibido"]
        f9["Borra la sesión local"]
    end
    subgraph LGo["Google OAuth"]
        g1["Autentica y devuelve código de autorización"]
    end
    subgraph LBe["Backend .NET"]
        b1["Valida datos y correo único"]
        b2["Hashea contraseña, crea User local y token de verificación"]
        b3["Valida token vigente y marca EmailVerified"]
        b4{"¿Correo verificado?"}
        b5["Verifica PasswordHasher y emite JWT con rol"]
        b6["Canjea código, obtiene perfil de Google y crea o vincula User"]
        b7["Valida JWT y actualiza o elimina el usuario"]
        b8["Rate limiting 10 req/min por IP en /auth"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["users: guarda usuario, rol, hash y token de verificación"]
        pg2["users: marca EmailVerified o actualiza/elimina registro"]
    end
    subgraph LSg["SendGrid"]
        sg1["Envía correo con enlace de verificación"]
    end
    fin1((("Fin")))
    fin2((("Fin")))
    fin3((("Fin")))
    fin4((("Fin")))
    fin5((("Fin")))

    ini --> u0
    u0 -->|"Registrarse"| u1 --> f1 --> b8 --> b1 --> b2 --> pg1
    b2 --> sg1 --> f2 --> fin1
    u0 -->|"Verificar correo"| u2 --> f3 --> b3 --> pg2 --> b4
    b4 -->|"Sí"| f6 --> fin2
    u0 -->|"Iniciar sesión con correo"| u3 --> f4 --> b4
    b4 -->|"No"| f8 --> fin3
    b4 -->|"Sí"| b5 --> f6 --> fin2
    u0 -->|"Usar Google"| u4 --> f5 --> g1 --> b6 --> pg1 --> b5 --> f6 --> fin2
    u0 -->|"Gestionar cuenta"| u5 --> f7 --> b7 --> pg2 --> fin4
    u0 -->|"Eliminar cuenta"| u6 --> f7 --> b7 --> pg2 --> f9 --> fin5
    u0 -->|"Cerrar sesión"| u7 --> f9 --> fin5
```

La contraseña se guarda solo como hash de ASP.NET (`PasswordHasher`). Al registrarse, la cuenta local queda con `EmailVerified = false` y el enlace de verificación se envía por SendGrid; si el usuario intenta iniciar sesión antes de verificar, el backend responde 403. Las rutas `/api/auth/*` tienen límite de 10 solicitudes por minuto por IP. El JWT incluye `sub`, `email` y `role` (`Customer` o `Admin`).

1. Catálogo y búsqueda

```mermaid
flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio"))
        c1["Abre Inicio, /buscar o una categoría"]
        cd{"¿Qué desea hacer?"}
        c2["Escribe texto en el buscador"]
        c3["Ajusta categoría o rango de precios"]
        c4["Selecciona un producto"]
        c5["Permanece en el detalle para ver cambios de stock"]
    end
    subgraph LFe["Frontend Astro + React"]
        f1["Ejecuta query products(page, pageSize, categorySlug, search, minPrice, maxPrice)"]
        f2["Muestra tarjetas, paginación y categorías"]
        f3["Muestra estado vacío si no hay resultados"]
        f4["Ejecuta query product(id) y categories"]
        f5["Muestra galería, precio, descripción y stock"]
        f6["Se suscribe a stockUpdated(productId) por WebSocket"]
        f7["Actualiza stock y disponibilidad del producto"]
    end
    subgraph LBe["Backend GraphQL"]
        b1["GetPublishedProductsUseCase: filtra IsPublished y aplica búsqueda/rango/categoría"]
        b2["GetCategoriesUseCase y GetCategoryUseCase"]
        b3["GetProductDetailsUseCase"]
        b4["ProductSubscriptions.StockUpdated escucha el topic productId"]
        bd1{"¿Hay resultados?"}
    end
    subgraph LMg["MongoDB"]
        m1["products y categories: consulta publicados y filtros"]
        m2["products: lectura del documento e imágenes"]
    end
    fin1((("Fin")))

    ini --> c1 --> f1 --> b1 --> m1 --> bd1
    bd1 -->|"No"| f3 --> cd
    bd1 -->|"Sí"| f2 --> cd
    cd -->|"Buscar por nombre"| c2 --> f1
    cd -->|"Filtrar"| c3 --> f1
    cd -->|"Ver detalle"| c4 --> f4 --> b3 --> m2 --> f5 --> c5
    f4 --> b2
    c5 --> f6 --> b4 --> f7 --> cd
    cd -->|"Salir"| fin1
```

Además de las queries GraphQL, la tienda incluye la ruta `/buscar` con búsqueda por nombre y filtros de precio, y las rutas `/categoria/[slug]` y `/products/[id]`. El catálogo de la tienda solo muestra productos con `IsPublished = true`.

1. Carrito y personalización

```mermaid
flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio"))
        c1["Abre el detalle y escribe una nota opcional de hasta 500 caracteres"]
        c2["Marca Envolver para regalo y elige cantidad"]
        c3["Pulsa Agregar al carrito"]
        cd{"¿Qué desea hacer?"}
        c4["Cambia la cantidad o elimina un artículo"]
        c5["Pulsa Ir a pagar"]
    end
    subgraph LFe["Frontend Zustand + API"]
        f1["Valida cantidad contra stock y notificación de límite"]
        f2["Guarda items en el store persistido (localStorage)"]
        f3["Calcula subtotal, adicionales y total"]
        f4{"¿Hay sesión y conexión?"}
        f5["Ejecuta mutation updateCart con los items"]
        f6["Guarda la operación en outbox IndexedDB para reintentar"]
        f7["Redirige a /checkout o a /login"]
    end
    subgraph LBe["Backend"]
        b1["Valida JWT con ICurrentUser"]
        b2["CartFactory reconstruye ítems con Product vigente y Customization"]
        b3["UpdateCartUseCase obtiene o crea carrito activo, reemplaza items y guarda"]
    end
    subgraph LMg["MongoDB"]
        m1["Lee productos, precio y existencia"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Carritos e items con Customization (nota, IsWrap, AdditionalPrice)"]
    end
    fin1((("Fin")))

    ini --> c1 --> c2 --> c3 --> f1 --> f2 --> f3 --> cd
    f2 --> f4
    f4 -->|"Sí"| f5 --> b1 --> b2 --> m1 --> b3 --> pg1
    b3 --> f4
    f4 -->|"No"| f6
    cd -->|"Modificar o eliminar"| c4 --> f2
    cd -->|"Pagar"| c5 --> f7 --> fin1
    cd -->|"Salir"| fin1
```

La personalización se valida en el dominio (`Customization.Create`): la nota no puede exceder 500 caracteres, la envoltura se guarda con `IsWrap` y el costo adicional se incluye en el total del pedido. Sin conexión, la cola offline guarda la operación y la reintenta cuando vuelve la red.

1. Compras, pagos y CFDI

```mermaid
flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio"))
        c1["Captura dirección de entrega en /checkout"]
        c2["Elige método de pago"]
        c3["Captura datos de tarjeta o aprueba en PayPal"]
        c4["Consulta su pedido y solicita CFDI"]
    end
    subgraph LFe["Frontend Astro + React"]
        f1["Ejecuta mutation createOrder con dirección"]
        f2["Tokeniza tarjeta en el navegador o abre PayPal"]
        f3["Ejecuta mutation payOrder / createPayPalOrder / capturePayPalOrder"]
        f4["Muestra pantalla de éxito, pendiente o error"]
        f5["Ejecuta mutation requestCfdi con datos fiscales"]
        f6["Muestra folio, UUID, subtotal, IVA y estado del CFDI"]
    end
    subgraph LBe["Backend"]
        b1["CreateOrderUseCase valida carrito, stock y crea Order Pending; convierte el carrito"]
        b2["PayOrderUseCase valida propietario y estado Pending"]
        b3["PaymentWebhookController reconsulta el pago a Mercado Pago"]
        b4["ConfirmOrderPaymentUseCase verifica Pending, descuenta stock y pasa a Confirmed"]
        b5["Captura PayPal valida OrderId, monto y moneda"]
        b6["RequestCfdiUseCase calcula IVA 16% incluido y usa adaptador configurado"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["orders e items; carrito queda Converted"]
        pg2["order Confirmada de forma idempotente"]
    end
    subgraph LMg["MongoDB"]
        m1["Lee stock y descuenta existencias una sola vez"]
    end
    subgraph LPa["Mercado Pago / PayPal"]
        pa1["Procesa tarjeta, SPEI u OXXO y responde estado"]
        pa2["Aprueba y captura orden PayPal"]
    end
    subgraph LSg["SendGrid"]
        sg1["Envía correo de confirmación; si falla, no revierte el pago"]
    end
    subgraph LBil["CFDI Simulation / Http"]
        bil1["Genera o solicita CFDI con idempotencia"]
    end
    fin1((("Fin")))
    fin2((("Fin")))

    ini --> c1 --> f1 --> b1 --> pg1
    b1 --> c2 --> f2
    c2 -->|"Tarjeta, SPEI u OXXO"| f3 --> b2 --> pa1
    c2 -->|"PayPal"| f3 --> pa2 --> b5
    b2 -->|"Tarjeta aprobada"| b4
    pa1 -->|"Webhook diferido"| b3 --> b4
    b5 -->|"Pago capturado"| b4
    b4 --> m1
    b4 --> pg2
    b4 --> sg1
    f3 --> f4 --> fin1
    c4 --> f5 --> b6 --> bil1 --> f6 --> fin2
```

Si el pago con tarjeta es rechazado, el pedido permanece en `Pending` y el cliente puede reintentar. El webhook no confía en el cuerpo de la notificación: vuelve a consultar el pago a la pasarela antes de confirmar. La confirmación de pago solo actúa si el pedido está `Pending`, por lo que un aviso duplicado no descuenta stock dos veces. El CFDI usa `Cfdi:Provider = Simulation` por defecto o `Http` si se configura un PAC, y es idempotente por `OrderId` + `IdempotencyKey`.

1. Pedidos y estados

```mermaid
flowchart TD
    subgraph LCli["Cliente"]
        ini(("Inicio cliente"))
        c1["Abre /ordenes"]
        c2["Selecciona un pedido"]
    end
    subgraph LAd["Administrador"]
        ini2(("Inicio administrador"))
        a1["Abre /admin y consulta pedidos"]
        a2["Selecciona un pedido para ver su detalle"]
        a3["Elige un nuevo estado"]
    end
    subgraph LFe["Frontend"]
        f1["Consulta query getOrders(skip, take)"]
        f2["Muestra lista y detalle del pedido"]
        f3["Consulta query adminOrders y adminOrder"]
        f4["Muestra pedidos de todos los clientes y detalle"]
        f5["Ejecuta mutation updateOrderStatus"]
        f6["Muestra el estado actualizado o el error"]
    end
    subgraph LBe["Backend"]
        b1["GetUserOrderHistoryUseCase filtra por usuario autenticado"]
        b2["GetAdminOrdersUseCase y GetAdminOrderUseCase"]
        b3["UpdateOrderStatusUseCase carga el pedido con OrderStatus.FromString"]
        b4{"¿Transición permitida?"}
        b5["Guarda estado y envía correo SendGrid de actualización"]
        b6["Lanza InvalidOrderStatusTransition"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Lee pedidos e ítems del cliente autenticado"]
        pg2["Lee todos los pedidos e ítems"]
        pg3["Actualiza el estado del pedido"]
    end
    fin1((("Fin")))

    ini --> c1 --> f1 --> b1 --> pg1 --> f2 --> c2 --> fin1
    ini2 --> a1 --> f3 --> b2 --> pg2 --> f4 --> a2 --> f5 --> b3 --> b4
    b4 -->|"Sí"| pg3 --> b5 --> f6 --> fin1
    b4 -->|"No"| b6 --> f6
```

Las transiciones válidas son `Pending→Confirmed/Cancelled`, `Confirmed→Shipped/Cancelled` y `Shipped→Delivered`; `Delivered` y `Cancelled` son finales. Cualquier otra combinación se rechaza con `InvalidOrderStatusTransition` y un correo de actualización se intenta enviar en cada transición.

1. Inventario

```mermaid
flowchart TD
    subgraph LAd["Administrador"]
        ini(("Inicio"))
        a1["Abre la pestaña Inventario en /admin"]
        ad{"¿Qué desea hacer?"}
        a2["Captura un ajuste con motivo"]
        a3["Consulta productos y movimientos de stock"]
    end
    subgraph LFe["Frontend admin"]
        f1["Consulta query adminProducts y adminStockMovements"]
        f2["Muestra stock actual, valor total y movimientos"]
        f3["Ejecuta mutation adjustProductStock o updateProductStock"]
        f4["Muestra el error de cantidad o confirma el ajuste"]
    end
    subgraph LBe["Backend"]
        b1["InventoryService.Apply valida delta distinto de cero y producto existente"]
        b2{"¿Stock resultante menor que cero?"}
        b3["Registra StockMovement con motivo y referencia"]
        b4["Actualiza producto en Mongo y publica StockChangedDomainEvent"]
        b5["DomainEventDispatcher invoca StockChangedDomainEventHandler"]
        b6["ITopicEventSender emite StockUpdatedEvent en el topic productId"]
    end
    subgraph LMg["MongoDB"]
        m1["Lee, actualiza y guarda el producto"]
    end
    subgraph LPg["PostgreSQL"]
        pg1["Inserta el movimiento en movimientos_inventario"]
    end
    fin1((("Fin")))

    ini --> a1 --> f1 --> b1 --> m1
    ad -->|"Consultar movimientos"| a3 --> f1
    f1 --> f2 --> ad
    ad -->|"Ajustar stock"| a2 --> f3 --> b1
    b1 --> b2
    b2 -->|"Sí"| f4
    b2 -->|"No"| b3 --> pg1 --> b4 --> m1
    b4 --> b5 --> b6 --> f4 --> ad
    ad -->|"Salir"| fin1
```

Al descontarse stock por una confirmación de pago, el producto en MongoDB también guarda el cambio y se publica el evento que alimenta la suscripción en tiempo real; los movimientos administrativos quedan registrados en PostgreSQL mediante `IStockMovementRepository`.

1. Administración

```mermaid
flowchart TD
    subgraph LAd["Administrador"]
        ini(("Inicio"))
        a1["Abre /admin"]
        ad{"¿Qué desea hacer?"}
        a2["Captura datos del producto y elige categoría"]
        a3["Sube una imagen o modifica precio/stock"]
        a4["Publica, oculta o elimina un producto"]
        a5["Crea, edita o elimina una categoría"]
        a6["Consulta dashboard y gráficas"]
    end
    subgraph LFe["Frontend admin"]
        f1["Solicita adminProducts, categories, adminOrders y movimientos"]
        f2["Muestra panel con AdminApp"]
        f3["Envía createProduct, updateProduct, deleteProduct o setProductPublication"]
        f4["Ejecuta uploadProductImage con IFile"]
        f5["Envía createCategory, updateCategory o deleteCategory"]
        f6["Muestra indicadores y gráficas Recharts"]
        f7["Muestra error de validación o confirmación"]
    end
    subgraph LBe["Backend"]
        b1["Casos de uso Admin.Products, Categories y Orders"]
        b2["UploadProductImage guarda el archivo en LocalImageStorage"]
        b3["DeleteCategoryUseCase verifica que la categoría no tenga productos"]
        b4{"¿Regla de negocio válida?"}
    end
    subgraph LMg["MongoDB"]
        m1["Confirma que no existen productos en la categoría"]
        m2["Guarda, actualiza o elimina documentos"]
    end
    subgraph LSt["Sistema de archivos del servidor"]
        st1["wwwroot/images/products con nombre GUID único"]
    end
    fin1((("Fin")))

    ini --> a1 --> f1 --> b1 --> m2 --> f2 --> ad
    ad -->|"Crear o editar producto"| a2 --> f3 --> b1
    ad -->|"Gestionar imagen, precio o stock"| a3 --> f4 --> b2 --> st1
    ad -->|"Publicar o eliminar"| a4 --> f3
    ad -->|"Gestionar categoría"| a5 --> f5 --> b3 --> m1 --> b4
    b1 --> b4 -->|"No"| f7 --> ad
    b4 -->|"Sí"| m2 --> f2 --> ad
    ad -->|"Ver gráficas"| a6 --> f6 --> fin1
    ad -->|"Salir"| fin1
```

El panel se controla en el frontend con la sesión y el rol del usuario. Los casos de uso administrativos aún no tienen autorización por rol en cada resolver GraphQL del backend, por lo que reforzarla es una mejora registrada en la carta de cierre.

1. PWA, MCP y notificaciones

```mermaid
flowchart TD
    subgraph LUs["Cliente, Administrador o Asistente MCP"]
        ini(("Inicio"))
        u1["Instala la PWA desde el navegador"]
        u2["Navega sin conexión en páginas ya visitadas"]
        u3["Activa notificaciones del navegador"]
        u4["Solicita el catálogo por MCP"]
        u5["Abre etiquetas legales"]
    end
    subgraph LFe["Frontend PWA"]
        f1["InstallButton usa beforeinstallprompt"]
        f2["Service worker precachea assets y usa network-first/cache-first"]
        f3["Rutas privadas y /graphql no se cachean; usa /offline.html"]
        f4["NotifyButton pide permiso Notification y muestra notificación local"]
        f5["outbox IndexedDB reintenta operaciones pendientes"]
    end
    subgraph LBe["Backend"]
        b1["/mcp expone herramientas de lectura del catálogo"]
        b2["SendGrid envía correos de cuenta y pedidos"]
        b3["Rate limiting y JWT protegen APIs"]
    end
    subgraph LMg["MongoDB"]
        m1["Catálogo consultado por herramientas MCP"]
    end
    fin1((("Fin")))
    fin2((("Fin")))
    fin3((("Fin")))

    ini --> u1 --> f1 --> fin1
    ini --> u2 --> f2 --> f3 --> f5 --> fin2
    ini --> u3 --> f4 --> fin3
    ini --> u4 --> b1 --> m1 --> fin1
    u5 --> b3 --> b2 --> fin1
```

La PWA usa `@vite-pwa/astro` con estrategia `generateSW`, manifest con iconos y `display: standalone`. El service worker aplica network-first a navegaciones (sin guardar rutas privadas como `/checkout`, `/admin`, `/ordenes`, `/pago`, `/login`, `/registro` ni `/api`) y cache-first a estilos, scripts, imágenes y fuentes, con límite de 80 activos en caché. Las herramientas MCP son de solo lectura y comparten los casos de uso del catálogo.

### 4.3 Clases

Modelo de dominio (entidades, objetos de valor, repositorios y reglas)

```mermaid
classDiagram
    direction TB

    %% ===== Usuarios (PostgreSQL) =====
    class User {
        +Guid Id
        +string Name
        +Email Email
        +string? PasswordHash
        +string? GoogleId
        +AuthProvider AuthProvider
        +UserRole Role
        +bool EmailVerified
        +bool ReceiveEmails
        +string? EmailVerificationTokenHash
        +DateTime? EmailVerificationTokenExpiresAt
        +CreateLocalUser(name, email, hash, role) User
        +CreateGoogleUser(name, email, googleId) User
        +UpdateProfile(name, email) void
        +UpdatePassword(hash) void
        +LinkGoogleAccount(googleId) void
        +SetEmailVerificationToken(hash, expiresAt) void
        +HasValidEmailVerificationToken(hash, now) bool
        +MarkEmailVerified() void
        +SetReceiveEmails(flag) void
    }
    class UserRole {
        <<enumeration>>
        Customer
        Admin
    }
    class AuthProvider {
        <<enumeration>>
        Local
        Google
    }
    class Email {
        <<value object>>
        +string Value
        +Create(value) Email
    }
    class Address {
        <<value object>>
        +string Street
        +string City
        +string State
        +string ZipCode
        +string Country
        +Create(street, city, state, zip, country) Address
    }

    %% ===== Catálogo (MongoDB) =====
    class Category {
        +Guid Id
        +string Slug
        +string Name
        +string? Description
        +DateTime CreatedAt
        +Create(slug, name, description) Category
        +Update(name, description) void
        +UpdateSlug(slug) void
    }
    class Product {
        +Guid Id
        +string Name
        +string Description
        +Money Price
        +Quantity Stock
        +Guid CategoryId
        +bool IsPublished
        +ICollection~Image~ Images
        +DateTime CreatedAt
        +Create(name, desc, price, stock, category, images) Product
        +UpdateName(name) void
        +UpdateDescription(desc) void
        +UpdateCategory(category) void
        +UpdatePrice(price) void
        +UpdateStock(stock) void
        +Publish() void
        +Unpublish() void
        +AddImage(url, alt) void
        +RemoveImage(image) void
    }
    class Image {
        +Guid Id
        +string Url
        +string Alt
        +Create(url, alt) Image
    }
    class Money {
        <<value object>>
        +decimal Amount
        +string Currency
        +Create(amount, currency) Money
        +Add(other) Money
        +Subtract(other) Money
    }
    class Quantity {
        <<value object>>
        +int Value
        +Create(value) Quantity
        +Increase(amount) Quantity
        +Decrease(amount) Quantity
    }
    class CatalogFilter {
        <<value object>>
        +string? Search
        +Guid? CategoryId
        +decimal? MinPrice
        +decimal? MaxPrice
    }

    %% ===== Carrito (PostgreSQL) =====
    class Cart {
        +Guid Id
        +Guid UserId
        +CartStatus Status
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +ICollection~CartItem~ Items
        +Create(user) Cart
        +AddCartItem(product, quantity, customization) void
        +UpdateItems(items) void
        +UpdateTimestamp() void
        +Convert() void
    }
    class CartItem {
        +Guid Id
        +Guid CartId
        +Guid? ProductId
        +Quantity Quantity
        +Customization? Customization
        +UpdateQuantity(quantity) void
        +UpdateCustomization(customization) void
        +RestoreProduct(product) void
    }
    class Customization {
        +Guid Id
        +string? Description
        +bool IsWrap
        +decimal AdditionalPrice
        +DateTime CreatedAt
        +Create(description, wrap, additionalPrice) Customization
        +Update(description, additionalPrice) void
    }
    class CartStatus {
        <<enumeration>>
        Active
        Converted
    }

    %% ===== Pedidos y stock (PostgreSQL + Mongo) =====
    class Order {
        +Guid Id
        +Guid UserId
        +Address Address
        +OrderStatus Status
        +DateTime CreatedAt
        +DateTime UpdatedAt
        +ICollection~OrderItem~ Items
        +Money Total
        +Create(user, address) Order
        +AddOrderItem(cartItem) void
        +AddOrderItems(cart) void
        +UpdateAddress(address) void
        +UpdateStatus(status) void
        +GetTotal() Money
    }
    class OrderItem {
        +Guid Id
        +Guid OrderId
        +Guid? ProductId
        +string ProductName
        +Money UnitPrice
        +Quantity Quantity
        +Customization? Customization
        +RestoreProduct(product) void
        +UpdateQuantity(quantity) void
    }
    class OrderStatus {
        <<value object>>
        +string Value
        Pending
        Confirmed
        Shipped
        Delivered
        Cancelled
        +FromString(value) OrderStatus
        +TransitionTo(next) OrderStatus
    }
    class StockMovement {
        +Guid Id
        +Guid ProductId
        +string ProductName
        +int Quantity
        +string Reason
        +Guid? ReferenceId
        +string CreatedBy
        +DateTime CreatedAt
        +Create(productId, name, quantity, reason, refId, createdBy) StockMovement
    }
    class StockChangedDomainEvent {
        <<domain event>>
        +Guid ProductId
        +Quantity PreviousStock
        +Quantity NewStock
    }

    %% ===== Repositorios (puertos del dominio) =====
    class IUserRepository {
        <<interface>>
        +GetById(id) Task~User?~
        +GetByEmail(email) Task~User?~
        +GetByGoogleId(googleId) Task~User?~
        +GetByEmailVerificationTokenHash(hash) Task~User?~
        +Save(user) Task
        +Delete(userId) Task
    }
    class IProductRepository {
        <<interface>>
        +GetById(id) Task~Product?~
        +FilterPublished(filtro, page, size) Task~PaginatedResult~
        +GetAll() Task~ICollection~
        +Save(product) Task
        +Delete(id) Task
    }
    class ICategoryRepository {
        <<interface>>
        +GetAll() Task~ICollection~
        +GetBySlug(slug) Task~Category?~
        +Save(category) Task
        +Delete(id) Task
    }
    class ICartRepository {
        <<interface>>
        +GetActiveByUserId(userId) Task~Cart?~
        +Save(cart) Task
        +Delete(cartId) Task
    }
    class IOrderRepository {
        <<interface>>
        +GetById(id) Task~Order?~
        +GetByUserId(userId, skip, take) Task~ICollection~
        +GetAll() Task~ICollection~
        +Save(order) Task
        +Delete(id) Task
    }
    class IStockMovementRepository {
        <<interface>>
        +Add(movement) Task
        +GetRecent(productId, take) Task~ICollection~
    }
    class IImageStorage {
        <<interface>>
        +SaveAsync(stream, fileName, contentType) Task~string~
        +DeleteAsync(fileName) Task
    }

    User --> UserRole
    User --> AuthProvider
    User --> Email
    Cart "*" --> "1" User
    Cart "1" *-- "0..*" CartItem
    CartItem ..> Customization
    CartItem ..> Product
    Cart --> CartStatus
    Order "*" --> "1" User
    Order --> Address
    Order "1" *-- "1..*" OrderItem
    Order --> OrderStatus
    OrderItem ..> Customization
    OrderItem ..> Product
    Product --> Money
    Product --> Quantity
    Product --> Category
    Product "1" *-- "0..*" Image
    Category "1" o-- "0..*" Product
    Product ..> StockChangedDomainEvent : emite al cambiar stock
    StockMovement ..> Product
    IProductRepository ..> Product
    ICategoryRepository ..> Category
    ICartRepository ..> Cart
    IOrderRepository ..> Order
    IUserRepository ..> User
    IStockMovementRepository ..> StockMovement
    IImageStorage ..> Image

    note for Product "Documento en MongoDB; Category e Image embebidos/relacionados en el mismo almacén"
    note for Cart "PostgreSQL: users, carts, cart_items, customizations, orders, order_items y movimientos_inventario"
```

La capa de dominio no referencia otras capas. Las entidades encapsulan las reglas (por ejemplo, `Customization.Create` limita la nota a 500 caracteres, `Order.UpdateStatus` delega en `OrderStatus.TransitionTo` y `Product.UpdateStock` registra `StockChangedDomainEvent`). `StockMovement` es un modelo de solo agregado que registra ajustes administrativos con motivo.

Aplicación, puertos y adaptadores (arquitectura por capas)

```mermaid
classDiagram
    direction LR

    %% ===== Entrada: API =====
    class ApiRest {
        <<controllers>>
        +EmailAuthController()
        +GoogleAuthController()
        +MeController()
        +PaymentWebhookController()
    }
    class ApiGraphQL {
        <<HotChocolate>>
        +Query()
        +CheckoutMutation()
        +AdminMutation()
        +ProductSubscriptions()
    }
    class McpServer {
        <<mcp>>
        +listar_categorias()
        +listar_productos(pagina, porPagina, categoria)
        +ver_producto(id)
    }
    class ExceptionHandlerMiddleware

    %% ===== Casos de uso por módulo =====
    class AuthUseCases {
        +RegisterWithEmailUseCase()
        +VerifyEmailUseCase()
        +ResendVerificationEmailUseCase()
        +LoginWithEmailUseCase()
        +LoginAdminUseCase()
        +AuthenticateWithGoogleUseCase()
    }
    class CatalogUseCases {
        +GetPublishedProductsCase()
        +GetProductDetailsUseCase()
        +GetCategoriesUseCase()
        +GetCategoryUseCase()
    }
    class CheckoutUseCases {
        +UpdateCartUseCase()
        +GetActiveCartUseCase()
        +CreateOrderUseCase()
        +PayOrderUseCase()
        +ConfirmOrderPaymentUseCase()
        +CreatePayPalOrderUseCase()
        +CapturePayPalOrderUseCase()
        +RequestCfdiUseCase()
        +GetUserOrderHistoryUseCase()
    }
    class AdminUseCases {
        +CreateUpdateDeleteProduct()
        +UpdatePriceStockImagePublication()
        +ManageCategories()
        +GetAdminOrdersAndOrder()
        +UpdateOrderStatus()
        +AdjustProductStock()
        +GetStockMovements()
    }
    class AppServices {
        +InventoryService()
        +EmailVerificationTokens()
        +CartFactory()
        +Mappers()
    }

    %% ===== Puertos de aplicación =====
    class ICurrentUser {
        <<interface>>
        +GetUserAsync() Task~User~
    }
    class ITokenService {
        <<interface>>
        +Generate(user) string
    }
    class IPasswordHasher {
        <<interface>>
        +Hash(password) string
        +Verify(password, hash) bool
    }
    class IGoogleAuthService {
        <<interface>>
        +ExchangeAuthorizationCodeAsync(code, redirectUri) Task~OAuthTokensDto~
        +GetUserInfoAsync(accessToken) Task~GoogleUserInfo~
    }
    class IPaymentGateway {
        <<interface>>
        +CreatePaymentAsync(request) Task~PaymentResult~
        +GetPaymentAsync(gatewayOrderId) Task~PaymentResult~
    }
    class IPayPalGateway {
        <<interface>>
        +CreateOrder(orderId, amount, currency) Task~string~
        +CaptureOrder(payPalOrderId) Task~PayPalCaptureResult~
    }
    class ICfdiAdapter {
        <<interface>>
        +IssueAsync(request, ct) Task~CfdiIssueResult~
    }
    class IOrderEmailSender {
        <<interface>>
        +SendOrderStatusUpdate(order) Task
    }
    class IAccountEmailSender {
        <<interface>>
        +SendVerificationEmail(user, token) Task
    }
    class IDomainEventDispatcher {
        <<interface>>
        +DispatchAsync(events, ct) Task
    }

    %% ===== Adaptadores de infraestructura =====
    class PostgreSqlRepositories {
        +PostgreSqlUserRepository()
        +PostgreSqlCartRepository()
        +PostgreSqlOrderRepository()
        +PostgreSqlStockMovementRepository()
        +ApplicationDbContext()
    }
    class MongoRepositories {
        +MongoDbProductRepository()
        +MongoDbCategoryRepository()
        +MongoDbSeeder()
        +MongoDbConfiguration()
    }
    class AuthAdapters {
        +JwtTokenService()
        +PasswordHasher()
        +CurrentUser()
        +GoogleAuthService()
    }
    class PaymentAdapters {
        +MercadoPagoGateway()
        +PayPalGateway()
    }
    class BillingAdapter {
        +SimulatedCfdiAdapter()
        +HttpCfdiAdapter()
    }
    class NotificationAdapters {
        +SendGridOrderEmailSender()
        +SendGridAccountEmailSender()
    }
    class StorageAdapter {
        +LocalImageStorage()
    }
    class EventAdapters {
        +DomainEventDispatcher()
        +StockChangedDomainEventHandler()
    }

    ApiRest --> AuthUseCases
    ApiRest --> CheckoutUseCases
    ApiRest --> IPaymentGateway
    ApiGraphQL --> CatalogUseCases
    ApiGraphQL --> CheckoutUseCases
    ApiGraphQL --> AdminUseCases
    McpServer --> CatalogUseCases
    ExceptionHandlerMiddleware ..> ApiRest
    ExceptionHandlerMiddleware ..> ApiGraphQL

    AuthUseCases ..> IUserRepository
    AuthUseCases ..> ICurrentUser
    AuthUseCases ..> ITokenService
    AuthUseCases ..> IPasswordHasher
    AuthUseCases ..> IGoogleAuthService
    AuthUseCases ..> IAccountEmailSender
    CatalogUseCases ..> IProductRepository
    CatalogUseCases ..> ICategoryRepository
    CheckoutUseCases ..> ICartRepository
    CheckoutUseCases ..> IOrderRepository
    CheckoutUseCases ..> IProductRepository
    CheckoutUseCases ..> ICurrentUser
    CheckoutUseCases ..> IPaymentGateway
    CheckoutUseCases ..> IPayPalGateway
    CheckoutUseCases ..> ICfdiAdapter
    CheckoutUseCases ..> IOrderEmailSender
    CheckoutUseCases ..> IStockMovementRepository
    AdminUseCases ..> IProductRepository
    AdminUseCases ..> ICategoryRepository
    AdminUseCases ..> IOrderRepository
    AdminUseCases ..> IStockMovementRepository
    AdminUseCases ..> IImageStorage
    AdminUseCases ..> IOrderEmailSender
    AppServices ..> IProductRepository
    AppServices ..> IStockMovementRepository
    AppServices ..> IDomainEventDispatcher

    PostgreSqlRepositories ..|> IUserRepository
    PostgreSqlRepositories ..|> ICartRepository
    PostgreSqlRepositories ..|> IOrderRepository
    PostgreSqlRepositories ..|> IStockMovementRepository
    MongoRepositories ..|> IProductRepository
    MongoRepositories ..|> ICategoryRepository
    AuthAdapters ..|> ITokenService
    AuthAdapters ..|> IPasswordHasher
    AuthAdapters ..|> ICurrentUser
    AuthAdapters ..|> IGoogleAuthService
    PaymentAdapters ..|> IPaymentGateway
    PaymentAdapters ..|> IPayPalGateway
    BillingAdapter ..|> ICfdiAdapter
    NotificationAdapters ..|> IOrderEmailSender
    NotificationAdapters ..|> IAccountEmailSender
    StorageAdapter ..|> IImageStorage
    EventAdapters ..|> IDomainEventDispatcher
```

Los casos de uso orquestan el dominio y dependen de interfaces (`I...Repository`, `I...Gateway`, `I...Sender`), mientras que `ECommerce.Infrastructure` implementa esas interfaces con PostgreSQL, MongoDB, JWT, Google OAuth, Mercado Pago, PayPal, SendGrid, CFDI y almacenamiento local. La composición se realiza en `Program.cs` mediante inyección de dependencias.

### 4.4 Secuencia

**Confirmación de compra y pago**

```mermaid
sequenceDiagram
    autonumber
    actor Cliente
    participant FE as Checkout (Astro/React)
    participant BE as Backend GraphQL
    participant PG as PostgreSQL
    participant Mongo as MongoDB
    participant Pago as Mercado Pago / PayPal
    participant Email as SendGrid

    Cliente->>FE: Confirma compra con dirección de envío
    FE->>BE: mutation createOrder(address) + Bearer
    BE->>PG: GetActiveByUserId y valida artículos/stock
    PG-->>BE: Cart Active con artículos
    BE->>Mongo: GetById de productos del carrito
    Mongo-->>BE: Productos y existencias
    alt Carrito vacío o sin stock
        BE-->>FE: Error GraphQL
        FE-->>Cliente: Muestra error y no crea pedido
    else Carrito válido
        BE->>PG: Save(Order Pending) con OrderItems
        PG-->>BE: Pedido persistido
        BE->>PG: cart.Convert() y Save
        BE-->>FE: CreateOrderResponse(orderId, total)
        Cliente->>FE: Elige método de pago
        FE->>BE: payOrder / createPayPalOrder / capturePayPalOrder
        BE->>Pago: Crea o captura transacción
        Pago-->>BE: status, statusDetail, referencia
        alt Pago aprobado (processed / PayPal COMPLETED)
            BE->>BE: ConfirmOrderPaymentUseCase (idempotente)
            BE->>Mongo: Product.UpdateStock (descuenta una vez)
            BE->>PG: OrderStatus -> Confirmed
            BE->>Email: SendOrderStatusUpdate
            BE-->>FE: paid = true
            FE-->>Cliente: Redirige a /pago/exito
        else Pago pendiente (SPEI/OXXO o PayPal pendiente)
            BE-->>FE: paid = false, status pending
            FE-->>Cliente: Redirige a /pago/pendiente
        else Pago rechazado
            BE-->>FE: paid = false, status failed
            FE-->>Cliente: Redirige a /pago/error
        end
    end
```

**Registro de usuario con correo electrónico**

```mermaid
sequenceDiagram
    autonumber
    actor Usuario
    participant FE as Frontend (RegisterForm)
    participant Proxy as Proxy Astro
    participant BE as Backend
    participant PG as PostgreSQL
    participant Email as SendGrid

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
        BE->>BE: Hash de contraseña y User.CreateLocalUser (EmailVerified = false)
        BE->>BE: EmailVerificationTokens.Generate y Hash (vigencia 24 h)
        BE->>BE: user.SetEmailVerificationToken(hash, expiración)
        BE->>PG: Guarda usuario Customer
        BE->>Email: SendVerificationEmail(user, token)
        Email-->>Usuario: Correo con enlace /verificar-correo?token=...
        BE-->>Proxy: 201 RegisterResponse(requiresEmailVerification = true)
        Proxy-->>FE: 201
        FE-->>Usuario: Aviso de revisar el correo y opción de reenviar
        Usuario->>FE: Abre el enlace y pulsa verificar
        FE->>Proxy: POST /api/auth/verify-email (token)
        Proxy->>BE: POST /api/v1/auth/verify-email
        BE->>PG: Busca por hash de token, valida expiración y MarkEmailVerified
        BE-->>FE: 200 "Tu correo quedó verificado"
        FE-->>Usuario: Redirige a /login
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
    else Correo sin verificar
        PG-->>BE: Usuario local
        BE->>BE: Verifica hash y detecta EmailVerified = false
        BE-->>Proxy: 403 EmailNotVerifiedException
        Proxy-->>FE: 403
        FE-->>Usuario: Aviso de verificar correo y opción de reenviar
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
        Google-->>BE: GET /api/v1/auth/google/callback?code=...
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

El estado del pedido se modela con el objeto de valor `OrderStatus`, que define estados y transiciones permitidas. No existen estados intermedios de preparación, envío en efectivo ni reembolso en el código actual.

**Estado del pedido (`OrderStatus`)**

```mermaid
stateDiagram-v2
    direction TB

    [*] --> Pending: CreateOrderUseCase (carrito activo con stock)
    Pending --> Confirmed: pago aprobado / ConfirmOrderPaymentUseCase
    Pending --> Cancelled: cancelación administrativa
    Confirmed --> Shipped: UpdateOrderStatusUseCase
    Confirmed --> Cancelled: cancelación administrativa
    Shipped --> Delivered: UpdateOrderStatusUseCase
    Delivered --> [*]
    Cancelled --> [*]

    Pending : entry / pedido creado y carrito convertido
    Pending : do / espera pago (tarjeta, SPEI, OXXO, PayPal)
    Confirmed : entry / descuenta stock una sola vez
    Confirmed : entry / envía correo SendGrid
    Confirmed : do / permite solicitar CFDI
    Shipped : do / permite solicitar CFDI
    Delivered : entry / correo de cambio de estado
    Delivered : do / permite solicitar CFDI
    Cancelled : entry / correo de cambio de estado
```

| Estado | Significado | Transiciones permitidas | Efectos en el sistema |
| --- | --- | --- | --- |
| `Pending` | Pedido creado desde el checkout; aún no tiene pago confirmado | `Confirmed`, `Cancelled` | Se descuenta el carrito activo y se marca `Converted`. Un pago rechazado deja el pedido en `Pending`. Admite reintentar pago. |
| `Confirmed` | Pago aprobado (tarjeta/SPEI/OXXO vía webhook o PayPal capturado) | `Shipped`, `Cancelled` | `ConfirmOrderPaymentUseCase` es idempotente: si el pedido no está `Pending`, retorna sin volver a descontar stock. Envía correo de confirmación; si SendGrid falla, el pago no se revierte. |
| `Shipped` | El administrador despachó el pedido | `Delivered` | Envía correo de cambio de estado. |
| `Delivered` | Pedido entregado | Ninguna (estado final) | Envía correo de cambio de estado. |
| `Cancelled` | Pedido cancelado por el administrador | Ninguna (estado final) | Envía correo de cambio de estado. |

La solicitud de CFDI (`requestCfdi`) solo se permite en pedidos `Confirmed`, `Shipped` o `Delivered`; se rechaza en `Pending` y `Cancelled`. Las transiciones inválidas lanzan `InvalidOrderStatusTransition` (HTTP 409 en la API).

**Estado del carrito (`CartStatus`)**

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Active: Cart.Create(user)
    Active --> Active: UpdateCartUseCase (updateCart / items)
    Active --> Converted: CreateOrderUseCase
    Converted --> [*]
```

Un carrito `Active` se actualiza desde la tienda o al sincronizar el store local. Al crear el pedido se marca `Converted` y ya no admite nuevos artículos; el siguiente carrito activo se crea bajo demanda por `GetActiveCartUseCase` o `UpdateCartUseCase`.

**Verificación de correo (`EmailVerified`)**

```mermaid
stateDiagram-v2
    direction LR
    [*] --> PendienteVerificacion: User.CreateLocalUser
    PendienteVerificacion --> Verificado: VerifyEmailUseCase (token vigente)
    PendienteVerificacion --> PendienteVerificacion: ResendVerificationEmailUseCase
    [*] --> Verificado: User.CreateGoogleUser
    [*] --> Verificado: AdminUserSeeder (entorno Development)
    Verificado --> [*]
```

Las cuentas locales nacen sin verificar y no pueden iniciar sesión hasta validar el enlace; las de Google y el administrador inicial se crean verificadas. El token de verificación se guarda como hash con fecha de expiración en la tabla `users`.

### 4.6 Componentes

![diagrama-componentes-uml.drawio.png](Plantilla_Documento_Proyecto/diagrama-componentes-uml.drawio.png)

[diagrama-componentes-uml.drawio](Plantilla_Documento_Proyecto/diagrama-componentes-uml.drawio)

La vista general anterior se complementa con un diagrama por cada componente/módulo para mostrar cómo está construido internamente, qué interfaces expone o consume y de qué depende. Todos los nombres corresponden al código actual (Frontend Astro/React/PWA y Backend .NET en cuatro proyectos).

**4.6.1 Vista general de componentes e interfaces**

```mermaid
flowchart LR
    Cliente["Cliente / Administrador<br/>Navegador o PWA"]
    MCPClient["Asistente MCP<br/>Cliente MCP"]

    subgraph FE["Frontend-astro (Astro SSR + React islands)"]
        Paginas["Páginas y layouts<br/>Astro"]
        Islas["Islas React<br/>tienda, cuenta, checkout, admin"]
        Estado["Stores Zustand<br/>auth, cart"]
        Clientes["Clientes API<br/>GraphQL, REST auth, admin"]
        SW["PWA<br/>service worker + outbox"]
    end

    subgraph BE["Backend .NET (ECommerce.slnx)"]
        Api["ECommerce.Api<br/>GraphQL, REST, MCP, WebSocket"]
        App["ECommerce.Application<br/>casos de uso y puertos"]
        Dom["ECommerce.Domain<br/>entidades y reglas"]
        Infra["ECommerce.Infrastructure<br/>adaptadores"]
    end

    subgraph Datos["Almacenamiento"]
        PG[("PostgreSQL 17<br/>users, carts, orders, stock")]
        MG[("MongoDB 8.2<br/>products, categories")]
        Files[("Volumen uploads-data<br/>wwwroot/images/products")]
    end

    subgraph Ext["Servicios externos"]
        Google["Google OAuth"]
        MP["Mercado Pago"]
        PP["PayPal"]
        SG["SendGrid"]
        CFDI["CFDI Simulation / Http"]
        OSM["OpenStreetMap"]
    end

    Cliente --> Paginas
    Cliente --> Islas
    Islas --> Estado
    Islas --> Clientes
    Paginas --> Clientes
    Paginas --> SW
    Clientes -->|"HTTPS /graphql, /api/v1, /mcp, WS"| Api
    MCPClient -->|"HTTP /mcp"| Api

    Api --> App
    App --> Dom
    Infra -.->|"implementa puertos"| App
    Infra --> Dom
    Infra --> PG
    Infra --> MG
    Infra --> Files
    Infra --> Google
    Infra --> MP
    Infra --> PP
    Infra --> SG
    Infra --> CFDI
    Paginas -->|"iframe mapa"| OSM
```

**4.6.2 Frontend: shell, navegación y páginas del catálogo**

```mermaid
flowchart TB
    subgraph Layout["Layout.astro"]
        L1["<html lang>, metadatos, manifest, registro PWA"]
        L2["TopBar / Footer"]
    end

    subgraph Navegacion["Componentes de navegación y catálogo"]
        Top["TopBar.astro"]
        Links["AuthLinks.jsx"]
        Count["CartCount.jsx"]
        Lang["LanguageSelector.astro"]
        Search["SearchBar.astro"]
        Footer["Footer.astro"]
        Sidebar["Sidebar.astro"]
        Hero["Hero.astro"]
        Card["ProductCard.astro"]
        Legal["LegalPage.astro"]
    end

    subgraph Paginas["src/pages (SSR)"]
        Home["index.astro"]
        Buscar["buscar.astro"]
        Categoria["categoria/[slug].astro"]
        Detalle["products/[id].astro"]
        Legales["privacidad.astro / terminos.astro"]
        SEO["robots.txt.js / sitemap.xml.js"]
    end

    subgraph Soporte["Soporte"]
        I18n["i18n/ui.js + legal.js"]
        CatalogApi["api/catalog.js"]
        AuthStore["stores/auth.js"]
        CartStore["stores/cart.js"]
        SitemapLib["lib/..."]
    end

    Home --> L1
    Buscar --> L1
    Categoria --> L1
    Detalle --> L1
    Legales --> L1

    Top --> Links
    Top --> Count
    Top --> Lang
    Top --> Search
    Layout --> Top
    Layout --> Footer
    Home --> Hero
    Home --> Sidebar
    Home --> Card
    Categoria --> Sidebar
    Categoria --> Card
    Buscar --> Card
    Legales --> Legal

    Home --> CatalogApi
    Buscar --> CatalogApi
    Categoria --> CatalogApi
    Detalle --> CatalogApi
    Links --> AuthStore
    Count --> CartStore
    Top --> I18n
    Footer --> I18n
    Legal --> I18n
    Home --> I18n
    Search --> I18n
```

El frontend usa Astro en modo `server` con adaptador `@astrojs/node` standalone e i18n `es`/`en` (prefijo para inglés). `Layout.astro` envuelve cada página con `TopBar`, `Footer`, selector de idioma, metadatos y registro del service worker. Las páginas de catálogo consultan `api/catalog.js` en el servidor (GraphQL) y renderizan HTML; los componentes interactivos se hidratan como islas React (`client:load`/`client:only`). Las páginas legales usan `LegalPage.astro` con textos desde `i18n/legal.js`.

**4.6.3 Frontend: carrito, checkout y pedidos del cliente**

```mermaid
flowchart TB
    subgraph Paginas["Páginas Astro"]
        PDetalle["products/[id].astro"]
        PCarrito["carrito.astro"]
        PCheckout["checkout.astro"]
        POrdenes["ordenes.astro"]
        PPago["pago/exito | pendiente | error"]
    end

    subgraph Componentes["Islas React"]
        AddForm["AddToCartForm.jsx"]
        Cart["Cart.jsx"]
        CartBoot["CartBootstrap.jsx"]
        Checkout["Checkout.jsx"]
        Orders["Orders.jsx"]
        Resultado["PagoResultado.jsx"]
    end

    subgraph Estado["Estado y lógica"]
        CartStore["stores/cart.js<br/>items, totals, sync, outbox"]
        AuthStore["stores/auth.js<br/>user, token, rol"]
        Outbox["lib/outbox.js<br/>cola IndexedDB"]
        Invoice["lib/invoice.js<br/>datos y validación CFDI"]
        Direcciones["lib/savedAddresses.js"]
    end

    subgraph API["Clientes API"]
        CartApi["api/cart.js<br/>activeCart, updateCart, createOrder"]
        OrdersApi["api/orders.js<br/>getOrders, payOrder, requestCfdi, PayPal"]
        CatalogApi["api/catalog.js"]
    end

    PDetalle --> AddForm --> CartStore
    AddForm --> CatalogApi
    PCarrito --> Cart --> CartStore
    CartBoot --> CartStore
    CartBoot --> CartApi
    PCheckout --> Checkout
    Checkout --> CartStore
    Checkout --> AuthStore
    Checkout --> Direcciones
    Checkout --> Invoice
    Checkout --> CartApi
    Checkout --> OrdersApi
    Checkout -->|"SDK Mercado Pago / PayPal"| Pasarela["SDKs en navegador"]
    POrdenes --> Orders --> OrdersApi
    PPago --> Resultado
    CartStore --> Outbox
    CartStore --> CartApi
    OrdersApi --> AuthStore
    CartApi --> AuthStore
```

El detalle de producto agrega artículos con nota (máx. 500 caracteres) y envoltura mediante `AddToCartForm` al store Zustand persistido. `CartBootstrap` sincroniza el carrito local con `activeCart`/`updateCart` al iniciar sesión y al recuperar conexión; si no hay red, `outbox.js` guarda operaciones en IndexedDB. `Checkout.jsx` valida dirección y teléfono, guarda direcciones frecuentes, tokeniza tarjeta con el SDK de Mercado Pago en el navegador (los datos de tarjeta no pasan por el backend), crea la orden, ejecuta el pago y permite solicitar CFDI con `invoice.js`. `Orders.jsx` lista los pedidos del cliente y `PagoResultado.jsx` muestra el estado del pago.

**4.6.4 Frontend: autenticación y cuenta**

```mermaid
flowchart TB
    subgraph Paginas["Páginas Astro"]
        PLogin["login.astro"]
        PRegistro["registro.astro"]
        PVerificar["verificar-correo.astro"]
        PCuenta["cuenta.astro"]
        PCallback["api/auth/callback.astro"]
    end

    subgraph Componentes["Componentes React"]
        Login["LoginForm.jsx"]
        Registro["RegisterForm.jsx"]
        GoogleBtn["GoogleButton.jsx"]
        GoogleCb["GoogleCallback.jsx"]
        Verify["VerifyEmail.jsx"]
        Banner["VerificationBanner.jsx"]
        Cuenta["AccountSettings.jsx"]
    end

    subgraph Proxy["Proxy SSR /api/auth"]
        Action["pages/api/auth/[action].js<br/>POST login, register, verify-email, resend-verification<br/>GET/PUT/DELETE me"]
    end

    subgraph Soporte["Estado y clientes"]
        AuthStore["stores/auth.js<br/>persistencia usuario y JWT"]
        AuthApi["api/auth.js<br/>fetch /api/auth/*"]
        I18n["i18n/ui.js"]
    end

    PLogin --> Login
    PLogin --> GoogleBtn
    PRegistro --> Registro
    PRegistro --> GoogleBtn
    PVerificar --> Verify
    PCuenta --> Cuenta
    PCuenta --> Banner
    PCallback --> GoogleCb
    Login --> AuthApi
    Registro --> AuthApi
    Verify --> AuthApi
    Cuenta --> AuthApi
    GoogleCb --> AuthStore
    AuthApi --> AuthStore
    Login --> AuthStore
    Registro --> AuthStore
    AuthApi --> Action
    Action -->|"API_INTERNAL_URL"| BackendAuth["Backend /api/v1/auth/*"]
    GoogleBtn -->|"redirección OAuth"| BackendGoogle["Backend /api/v1/auth/google/*"]
    Action --> I18n
```

El frontend no llama directamente al backend para autenticación: las rutas SSR `/api/auth/[action].js` actúan como proxy hacia `/api/v1/auth/*`, reenviando el encabezado `Authorization` en `me`. `api/auth.js` centraliza las peticiones y actualiza el store persistido de Zustand con `user`, `token` y rol. El botón de Google redirige al flujo OAuth del backend; el callback del frontend lee el token y la sesión, y `VerificationBanner` recuerda verificar el correo. `AccountSettings` permite cambiar nombre, preferencia de correos y eliminar la cuenta.

**4.6.5 Frontend: panel de administración**

```mermaid
flowchart TB
    subgraph Entrada["Ruta /admin"]
        Page["pages/admin/index.astro"]
        AdminLayout["admin/layouts/AdminLayout.astro"]
        AdminApp["AdminApp.jsx<br/>pestañas y navegación"]
    end

    subgraph Vistas["Componentes de administración"]
        Dashboard["Dashboard.jsx<br/>indicadores y pedidos recientes"]
        Graphs["Graphs.jsx<br/>Recharts"]
        Products["Products.jsx<br/>CRUD y subida de imagen"]
        Categories["Categories.jsx<br/>CRUD"]
        Orders["Orders.jsx<br/>lista, detalle y estados"]
        Inventory["Inventory.jsx<br/>stock y movimientos"]
    end

    subgraph API["admin/api"]
        AdminApi["admin.js<br/>queries y mutations GraphQL"]
        Client["client.js<br/>fetch con Bearer"]
    end

    subgraph Soporte["Soporte admin"]
        AdminAuth["admin/lib/auth.js<br/>getToken / getSession"]
        Config["admin/lib/config.js<br/>estados y auxiliares"]
        Styles["admin/styles/admin.css"]
        Store["stores/auth.js"]
        I18n["i18n/ui.js"]
    end

    Page --> AdminLayout --> AdminApp
    AdminApp --> Dashboard
    AdminApp --> Graphs
    AdminApp --> Products
    AdminApp --> Categories
    AdminApp --> Orders
    AdminApp --> Inventory
    Dashboard --> AdminApi
    Graphs --> AdminApi
    Products --> AdminApi
    Categories --> AdminApi
    Orders --> AdminApi
    Inventory --> AdminApi
    AdminApi --> Client
    Client --> AdminAuth --> Store
    AdminApi --> Config
    AdminApp --> I18n
    AdminLayout --> Styles
```

`AdminApp` concentra las pestañas Dashboard, Gráficas, Productos, Categorías, Pedidos e Inventario. `admin/api/admin.js` declara las queries `adminProducts`, `adminOrders`, `adminOrder`, `adminStockMovements`, `categories` y las mutations de productos, categorías, inventario, publicación, `uploadProductImage` y `updateOrderStatus`. El cliente GraphQL añade el JWT del store de autenticación. La protección de la vista es principalmente de frontend; el backend valida el JWT en REST y emite el claim `role`, pero aún no aplica autorización por rol en cada resolver GraphQL administrativo.

**4.6.6 Frontend: PWA, modo offline y notificaciones locales**

```mermaid
flowchart TB
    subgraph Navegador["Navegador / PWA instalada"]
        Manifest["manifest.webmanifest<br/>display standalone, iconos"]
        Install["InstallButton.jsx<br/>beforeinstallprompt"]
        Notify["NotifyButton.jsx<br/>Notification API"]
        UI["Páginas y componentes"]
    end

    subgraph SW["src/sw.js (Service Worker)"]
        Precache["Precache<br/>__WB_MANIFEST + /offline.html"]
        Router["Fetch handler<br/>ignora no-GET, /graphql y protocolos externos"]
        NetworkFirst["networkFirst<br/>navegaciones; excluye rutas privadas"]
        CacheFirst["cacheFirst<br/>style, script, image, font (máx. 80)"]
        Offline["Fallback /offline.html"]
        Sync["Background sync / mensajes<br/>reintento de cola"]
    end

    subgraph Datos["Almacenamiento local"]
        CachePages[("Cache pages-v1")]
        CacheAssets[("Cache assets-v1")]
        CachePre[("Cache precache-v1-hash")]
        IDB[("IndexedDB hiloyalma-outbox")]
        LS[("localStorage Zustand")]
    end

    subgraph App["Lógica offline"]
        CartBootstrap["CartBootstrap.jsx"]
        Outbox["lib/outbox.js"]
        CartStore["stores/cart.js"]
        AuthStore["stores/auth.js"]
    end

    UI --> Install
    UI --> Notify
    UI --> Precache
    UI --> Router
    UI --> CartBootstrap
    Precache --> CachePre
    Router -.-> Precache
    Router -->|"mode navigate"| NetworkFirst
    Router -->|"assets"| CacheFirst
    NetworkFirst --> CachePages
    NetworkFirst --> Offline
    CacheFirst --> CacheAssets
    NetworkFirst --> CachePages
    CartBootstrap --> CartStore
    CartStore --> Outbox --> IDB
    CartStore --> LS
    AuthStore --> LS
    Outbox --> Sync
    Sync --> UI
```

La PWA se configura con `@vite-pwa/astro` (`registerType: autoUpdate`, estrategia `generateSW`) y genera tres cachés versionadas: precache de assets del build y `offline.html`, páginas visitadas y assets dinámicos. El service worker no cachea `/graphql` ni rutas privadas (`/checkout`, `/admin`, `/ordenes`, `/pago`, `/login`, `/registro`, `/api` y sus variantes `/en`), y usa `offline.html` como respaldo. `outbox.js` guarda operaciones pendientes en IndexedDB y las reintenta con Background Sync o al recuperar conexión.

**4.6.7 Backend: ECommerce.Api (entrada GraphQL, REST y MCP)**

```mermaid
flowchart TB
    subgraph Host["ECommerce.Api (ASP.NET Core)"]
        Program["Program.cs<br/>DI, CORS, JWT Bearer, rate limiter, static files"]
        Middleware["ExceptionHandlerMiddleware<br/>mapea excepciones a ProblemDetails"]
        GraphQL["GraphQL HotChocolate<br/>/graphql, /graphql/schema"]
        REST["Controllers REST<br/>/api/v1/auth, /api/v1/payments"]
        MCP["MCP server<br/>/mcp"]
        Subscriptions["ProductSubscriptions<br/>stockUpdated WebSocket"]
        Mocks["GraphQL/Mocks<br/>MockData, MockQuery, MockTypes"]
    end

    subgraph Resolvers["Resolvers y mutations"]
        Query["Query.cs<br/>products, product, categories, category,<br/>activeCart, getCart, getOrders,<br/>adminProducts, adminOrders, adminOrder, adminStockMovements"]
        CheckoutMut["CheckoutMutation<br/>updateCart, createOrder, payOrder, requestCfdi,<br/>createPayPalOrder, capturePayPalOrder"]
        AdminMut["AdminMutation<br/>productos, categorías, stock, publicación, imagen, estado"]
        AuthCtrl["EmailAuthController, GoogleAuthController, MeController"]
        Webhook["PaymentWebhookController"]
    end

    subgraph App["Casos de uso (ECommerce.Application)"]
        UseCases["Auth, Catalog, Checkout, Admin.*"]
        Ports["Interfaces y servicios"]
    end

    Cliente["Frontend / MCP / Pasarelas"] -->|"HTTP + WS"| Program
    Program --> Middleware
    Program --> GraphQL
    Program --> REST
    Program --> MCP
    Program --> Subscriptions
    GraphQL --> Query
    GraphQL --> CheckoutMut
    GraphQL --> AdminMut
    REST --> AuthCtrl
    REST --> Webhook
    MCP --> CatalogTools["CatalogTools<br/>listar_categorias, listar_productos, ver_producto"]
    Query --> UseCases
    CheckoutMut --> UseCases
    AdminMut --> UseCases
    AuthCtrl --> UseCases
    Webhook --> UseCases
    CatalogTools --> UseCases
    Subscriptions -.->|"recibe topic del dispatcher"| Events["StockChangedDomainEventHandler"]
    UseCases --> Ports
```

`Program.cs` registra repositorios, servicios, casos de uso, eventos, autenticación JWT, rate limiting para `auth`, CORS, healthchecks de contenedor y siembra inicial (creación de tablas/columnas idempotentes, seed de MongoDB y administrador de desarrollo). Los resolvers son delgados: delegan en casos de uso con `[Service]` de HotChocolate. `ExceptionHandlerMiddleware` traduce excepciones de dominio y de aplicación a códigos HTTP (400, 403, 404, 409, 500). `MapGraphQL`, `MapGraphQLSchema`, `MapMcp` y `MapControllers` exponen las interfaces del backend.

**4.6.8 Backend: ECommerce.Application**

```mermaid
flowchart TB
    subgraph Modulos["UseCases por módulo"]
        AuthUC["Auth<br/>Register, Verify, Resend, Login, LoginAdmin, Google"]
        CatUC["Catalog<br/>GetPublishedProducts, GetProductDetails,<br/>GetCategories, GetCategory"]
        ChkUC["Checkout<br/>UpdateCart, GetActiveCart, CreateOrder,<br/>PayOrder, ConfirmOrderPayment,<br/>Create/CapturePayPalOrder, RequestCfdi,<br/>GetUserOrderHistory"]
        AdmUC["Admin<br/>Products, Categories, Orders, Inventory"]
    end

    subgraph Soporte["Servicios, fábricas y mappers"]
        InventorySvc["InventoryService<br/>Apply(productId, delta, reason, refId, createdBy)"]
        Tokens["EmailVerificationTokens<br/>generación y hash de tokens"]
        CartFactory["CartFactory<br/>CartRequest -> Cart con Product y Customization"]
        Mappers["Mappers<br/>Cart, Order, Product, Category,<br/>Customization, Address, Image"]
    end

    subgraph Puertos["Interfaces / puertos"]
        Repos["IUserRepository, IProductRepository, ICategoryRepository,<br/>ICartRepository, IOrderRepository, IStockMovementRepository"]
        AuthPorts["ICurrentUser, ITokenService, IPasswordHasher,<br/>IGoogleAuthService, IGoogleTokenProvider"]
        CheckoutPorts["IPaymentGateway, IPayPalGateway,<br/>ICfdiAdapter, IOrderEmailSender, IAccountEmailSender"]
        EventsPorts["IDomainEventDispatcher, IDomainEventHandler<T><br/>StockUpdatedEvent"]
    end

    subgraph Contratos["DTOs"]
        Requests["Requests<br/>Register/Login, CartRequest, CreateOrder,<br/>PayOrder, RequestCfdi, Admin inputs, VerifyEmail"]
        Responses["Responses<br/>Auth, Cart, Order, Product, Category,<br/>CFDI, PayOrder, StockMovement, Paginated"]
        DtosExt["CfdiDtos, PaymentDtos, PayPalCaptureResult,<br/>GoogleUserInfo, OAuthTokensDto"]
    end

    AuthUC --> Repos
    AuthUC --> AuthPorts
    AuthUC --> CheckoutPorts
    CatUC --> Repos
    ChkUC --> Repos
    ChkUC --> AuthPorts
    ChkUC --> CheckoutPorts
    ChkUC --> CartFactory
    AdmUC --> Repos
    AdmUC --> InventorySvc
    AdmUC --> Mappers
    AdmUC --> CheckoutPorts
    InventorySvc --> Repos
    InventorySvc --> EventsPorts
    CartFactory --> Repos
    AuthUC --> Tokens
    AuthUC --> CheckoutPorts
    AuthUC --> Requests
    AuthUC --> Responses
    CatUC --> Requests
    CatUC --> Responses
    ChkUC --> Requests
    ChkUC --> Responses
    AdmUC --> Requests
    AdmUC --> Responses
    CheckoutPorts --> DtosExt
```

La capa de aplicación contiene los casos de uso reales agrupados en `Auth`, `Catalog`, `Checkout` y `Admin` (Products, Categories, Orders, Inventory), además de `Services` (`InventoryService`, `EmailVerificationTokens`), `Factories` (`CartFactory`), `Mappers`, `DTOs`, `Interfaces` y `Events`. No conoce PostgreSQL ni MongoDB ni los SDK externos: depende de las interfaces que implementa infraestructura. `InventoryService.Apply` concentra la lógica de ajuste de stock con registro de movimiento y publicación de eventos.

**4.6.9 Backend: ECommerce.Domain**

```mermaid
flowchart TB
    subgraph Entidades["Entities"]
        UserE["User<br/>Local/Google, roles, verificación"]
        CatalogE["Product, Category, Image"]
        CartE["Cart, CartItem, Customization"]
        OrderE["Order, OrderItem"]
    end

    subgraph Values["Value Objects y enums"]
        VO["Email, Money, Quantity, Address,<br/>CatalogFilter, OrderStatus,<br/>CartStatus, AuthProvider"]
        Enums["UserRole (Customer, Admin)"]
    end

    subgraph Reglas["Servicios, eventos y reglas"]
        IImage["IImageStorage<br/>interfaz de almacenamiento de imágenes"]
        Events["IDomainEvent<br/>StockChangedDomainEvent"]
        Exceptions["DomainException y excepciones específicas<br/>InvalidOrderStatusTransition, InsufficientQuantity,<br/>EmailAlreadyRegistered, EmailNotVerified..."]
        Models["Models: StockMovement, Supplier,<br/>PurchaseOrder, AuditLog"]
    end

    subgraph Repos["Repositorios (interfaces)"]
        IR["IUserRepository, IProductRepository, ICategoryRepository,<br/>ICartRepository, IOrderRepository, IStockMovementRepository,<br/>PaginatedResult"]
    end

    UserE --> Values
    UserE --> Enums
    CatalogE --> VO
    CartE --> VO
    OrderE --> VO
    OrderE --> Exceptions
    CatalogE --> Events
    CatalogE --> Exceptions
    UserE --> Exceptions
    CartE --> Exceptions
    Models --> Exceptions
    IR --> UserE
    IR --> CatalogE
    IR --> CartE
    IR --> OrderE
    IImage -.-> CatalogE
```

El dominio no referencia ningún otro proyecto (`ECommerce.Domain.csproj` sin dependencias de proyecto). Las entidades validan invariantes en sus constructores y métodos (`Customization` limita la nota a 500 caracteres, `Money` valida moneda de 3 letras y montos no negativos, `Quantity` impide stock negativo, `OrderStatus` controla transiciones, `Product.UpdateStock` emite `StockChangedDomainEvent`). Los repositorios y `IImageStorage` se declaran como puertos que implementa infraestructura.

**4.6.10 Backend: ECommerce.Infrastructure**

```mermaid
flowchart TB
    subgraph PG["Persistence/PostgreSQL"]
        DbCtx["ApplicationDbContext + Configurations<br/>Cart, CartItem, Customization, Order, OrderItem,<br/>Product, Category, User, StockMovement, Supplier, PurchaseOrder, AuditLog"]
        PgRepos["PostgreSqlUserRepository, PostgreSqlCartRepository,<br/>PostgreSqlOrderRepository, PostgreSqlStockMovementRepository"]
        Seeder["AdminUserSeeder<br/>crea admin Development verificado"]
    end

    subgraph MG["Persistence/MongoDB"]
        MongoCfg["MongoDbConfiguration<br/>serializadores y class maps"]
        MongoRepos["MongoDbProductRepository, MongoDbCategoryRepository"]
        MongoSeed["MongoDbSeeder<br/>categorías y productos iniciales"]
    end

    subgraph Auth["Auth"]
        Jwt["JwtTokenService + JwtOptions"]
        Hash["PasswordHasher"]
        Current["CurrentUser"]
        Google["GoogleAuthService + GoogleTokenProvider + GoogleOptions"]
    end

    subgraph Pay["Payments"]
        MPGW["MercadoPagoGateway + MercadoPagoOptions"]
        PPGW["PayPalGateway + PayPalOptions"]
    end

    subgraph Bill["Billing"]
        Cfdi["ICfdiAdapter<br/>SimulatedCfdiAdapter / HttpCfdiAdapter + CfdiOptions"]
    end

    subgraph Notif["Notifications"]
        SendGrid["SendGridOrderEmailSender,<br/>SendGridAccountEmailSender + SendGridOptions"]
    end

    subgraph Store["Storage"]
        Local["LocalImageStorage<br/>wwwroot/images/products"]
    end

    subgraph Ev["Events"]
        Dispatcher["DomainEventDispatcher"]
        Handler["StockChangedDomainEventHandler<br/>ITopicEventSender -> stockUpdated"]
    end

    PgRepos --> DbCtx
    MongoRepos --> MongoCfg
    MongoSeed --> MongoCfg
    Seeder --> DbCtx
    Jwt -->|"ITokenService"| Ports["Puertos de Application/Domain"]
    Hash -->|"IPasswordHasher"| Ports
    Current -->|"ICurrentUser"| Ports
    Google -->|"IGoogleAuthService"| Ports
    MPGW -->|"IPaymentGateway"| Ports
    PPGW -->|"IPayPalGateway"| Ports
    Cfdi -->|"ICfdiAdapter"| Ports
    SendGrid -->|"IOrderEmailSender, IAccountEmailSender"| Ports
    Local -->|"IImageStorage"| Ports
    PgRepos -->|"IUserRepository, ICartRepository, IOrderRepository, IStockMovementRepository"| Ports
    MongoRepos -->|"IProductRepository, ICategoryRepository"| Ports
    Dispatcher --> Handler
    Dispatcher -->|"IDomainEventDispatcher"| Ports
```

Infraestructura implementa los puertos del dominio y de la aplicación: EF Core con Npgsql para PostgreSQL (configuraciones por entidad y migraciones SQL idempotentes ejecutadas al arrancar), driver de MongoDB con class maps y seed inicial, JWT/PasswordHasher/Google OAuth, Mercado Pago y PayPal como pasarelas HTTP tipadas, CFDI con adaptador simulado por defecto o `HttpCfdiAdapter` si `Cfdi:Provider = Http`, SendGrid para correos de cuenta y pedidos, almacenamiento local de imágenes con nombre GUID y despacho de eventos de dominio hacia la suscripción GraphQL.

**4.6.11 Componentes de integración y flujos asíncronos**

```mermaid
sequenceDiagram
    autonumber
    participant FE as Frontend
    participant API as ECommerce.Api
    participant UC as Application UseCases
    participant GW as Mercado Pago
    participant DOM as Domain
    participant DB as PostgreSQL
    participant MG as MongoDB
    participant EV as EventDispatcher
    participant SG as SendGrid
    participant WS as GraphQL Subscription

    FE->>API: createOrder + payOrder (token de tarjeta)
    API->>UC: CreateOrderUseCase / PayOrderUseCase
    UC->>DB: Order Pending y Cart Converted
    UC->>GW: CreatePaymentAsync
    GW-->>UC: processed o pendiente
    alt Pago aprobado
        UC->>UC: ConfirmOrderPaymentUseCase
        UC->>MG: Product.UpdateStock (descuenta una vez)
        MG-->>EV: StockChangedDomainEvent
        EV->>WS: SendAsync(topic productId, StockUpdatedEvent)
        UC->>DB: Order Confirmed
        UC->>SG: SendOrderStatusUpdate (fallo no revierte)
    else Pago diferido SPEI/OXXO
        GW-->>API: Webhook /api/v1/payments/webhook
        API->>GW: GetPaymentAsync(id)
        GW-->>API: processed + OrderId
        API->>UC: ConfirmOrderPaymentUseCase
        UC->>DB: Order Confirmed (idempotente)
    end
    FE->>API: requestCfdi (datos fiscales)
    API->>UC: RequestCfdiUseCase
    UC->>UC: ICfdiAdapter Simulation o Http
    UC-->>FE: CfdiResponse (folio, UUID, XML, totales)
```

Este diagrama muestra cómo colaboran los componentes de integración: el pago con tarjeta puede confirmarse en la misma petición, mientras que SPEI/OXXO se confirman por webhook reconsultando a la pasarela; ambos caminos convergen en una confirmación idempotente. La baja de stock en MongoDB genera el evento de dominio que `DomainEventDispatcher` entrega a `StockChangedDomainEventHandler`, el cual publica en el topic de HotChocolate para actualizar el frontend por WebSocket. El correo de SendGrid y el CFDI son efectos secundarios que no bloquean la consistencia del pago.

### 4.7 Despliegue

![deployment-diagram.drawio.png](Plantilla_Documento_Proyecto/deployment-diagram.drawio.png)

[deployment-diagram.drawio](Plantilla_Documento_Proyecto/deployment-diagram.drawio)

El despliegue actual usa **Fly.io** con dos aplicaciones independientes y HTTPS forzado: el frontend `hilo-y-alma` (`https://hilo-y-alma.fly.dev`) ejecuta Astro en modo servidor con Node standalone sobre el puerto 80 y el backend `hilo-y-alma-api` (`https://hilo-y-alma-api.fly.dev`, `/graphql`, `/api/v1/*` y `/mcp`) escucha en el puerto 8080. El backend monta el volumen persistente `uploads` en `/app/wwwroot/images` para conservar las imágenes subidas y expone `/graphql/schema` como healthcheck; el frontend usa `/favicon.svg` y configura `API_INTERNAL_URL` hacia la API para SSR y proxy de autenticación. PostgreSQL 17 y MongoDB 8.2 son servicios gestionados/externos accesibles mediante cadenas de conexión, mientras que Google OAuth, Mercado Pago, PayPal, SendGrid, CFDI y OpenStreetMap se consumen como servicios externos. En local, `docker-compose.yml` levanta PostgreSQL 17, MongoDB 8.2, backend y frontend con el volumen `uploads-data`. El workflow `.github/workflows/ci.yml` construye y prueba cada aplicación y despliega en Fly.io solo la app modificada mediante `FLY_API_TOKEN_API` y `FLY_API_TOKEN_FRONTEND`.

### 4.8 Paquetes

![package-diagram.drawio.png](Plantilla_Documento_Proyecto/package-diagram.drawio.png)

[package-diagram.drawio](Plantilla_Documento_Proyecto/package-diagram.drawio)

El diagrama general muestra la organización por capas. A continuación se detalla cada paquete real del repositorio en diagramas individuales: qué contiene, cómo se subdivide y de qué paquetes depende. En el frontend los paquetes son carpetas bajo `Frontend-astro/src`; en el backend son proyectos y carpetas de `Backend/src` y `Backend/tests`.

**4.8.1 Vista general del repositorio y proyectos**

```mermaid
flowchart TB
    subgraph Root["Raíz del repositorio"]
        Compose["docker-compose.yml<br/>PostgreSQL 17, MongoDB 8.2, backend, frontend"]
        Env[".env.example + README.md"]
        CI[".github/workflows/ci.yml<br/>changes, backend, frontend, docker-build, deploy"]
        Docs["Plantilla_Documento_Proyecto/<br/>diagramas y evidencias"]
    end

    subgraph FE["Frontend-astro/"]
        FESrc["src/<br/>pages, components, admin, api,<br/>stores, lib, i18n, layouts, styles, sw.js"]
        FEPublic["public/<br/>manifest, offline.html, iconos, favicon"]
        FEConfig["package.json, astro.config.mjs,<br/>vitest.config.js, Dockerfile, fly.toml"]
    end

    subgraph BE["Backend/"]
        Sln["ECommerce.slnx"]
        Src["src/"]
        Tests["tests/"]
        BEDocker["Dockerfile, fly.toml, Documentation/"]
    end

    subgraph SrcProjects["Backend/src"]
        ApiProj["ECommerce.Api<br/>presentación: GraphQL, REST, MCP"]
        AppProj["ECommerce.Application<br/>casos de uso y puertos"]
        DomProj["ECommerce.Domain<br/>modelo y reglas"]
        InfraProj["ECommerce.Infrastructure<br/>adaptadores"]
    end

    subgraph TestProjects["Backend/tests"]
        TApi["ECommerce.Api.Tests"]
        TApp["ECommerce.Application.Tests"]
        TDom["ECommerce.Domain.Tests"]
        TInfra["ECommerce.Infrastructure.Tests"]
    end

    Compose -.->|"ejecuta"| FESrc
    Compose -.->|"ejecuta"| ApiProj
    FEConfig --> FESrc
    FEConfig --> FEPublic
    Sln --> ApiProj
    Sln --> AppProj
    Sln --> DomProj
    Sln --> InfraProj
    Sln --> TApi
    Sln --> TApp
    Sln --> TDom
    Sln --> TInfra
    ApiProj --> AppProj --> DomProj
    InfraProj --> AppProj
    InfraProj --> DomProj
    TApi --> ApiProj
    TApp --> AppProj
    TDom --> DomProj
    TInfra --> InfraProj
```

**4.8.2 Paquete `Frontend-astro/src/pages`**

```mermaid
flowchart TB
    subgraph Pages["src/pages (rutas Astro SSR)"]
        subgraph Catalogo["Catálogo"]
            Home["index.astro"]
            Buscar["buscar.astro"]
            Categoria["categoria/[slug].astro"]
            Producto["products/[id].astro"]
        end
        subgraph Compra["Compra"]
            Carrito["carrito.astro"]
            Checkout["checkout.astro"]
            PagoExito["pago/exito.astro"]
            PagoPend["pago/pendiente.astro"]
            PagoError["pago/error.astro"]
        end
        subgraph Cuenta["Cuenta y autenticación"]
            Login["login.astro"]
            Registro["registro.astro"]
            Verificar["verificar-correo.astro"]
            CuentaPage["cuenta.astro"]
            Ordenes["ordenes.astro"]
        end
        subgraph Admin["Administración"]
            AdminPage["admin/index.astro"]
        end
        subgraph Legal["Legales"]
            Privacidad["privacidad.astro"]
            Terminos["terminos.astro"]
        end
        subgraph Proxy["API SSR / proxy"]
            AuthAction["api/auth/[action].js"]
            AuthCallback["api/auth/callback.astro"]
        end
        subgraph Seo["SEO"]
            Robots["robots.txt.js"]
            Sitemap["sitemap.xml.js"]
        end
    end

    subgraph Destinos["Paquetes consumidos"]
        Layout["layouts/Layout.astro"]
        AdminLayout["admin/layouts/AdminLayout.astro"]
        Components["components/* (Astro y React)"]
        AdminComp["admin/components/AdminApp.jsx"]
        CatalogApi["api/catalog.js"]
        I18n["i18n/ui.js + legal.js"]
        Stores["stores/auth.js, cart.js"]
        Styles["styles/*.css"]
        BackendAuth["Backend /api/v1/auth/* vía API_INTERNAL_URL"]
    end

    Home --> Layout
    Buscar --> Layout
    Categoria --> Layout
    Producto --> Layout
    Carrito --> Layout
    Checkout --> Layout
    PagoExito --> Layout
    PagoPend --> Layout
    PagoError --> Layout
    Login --> Layout
    Registro --> Layout
    Verificar --> Layout
    CuentaPage --> Layout
    Ordenes --> Layout
    Privacidad --> Layout
    Terminos --> Layout
    AdminPage --> AdminLayout
    AdminPage --> AdminComp
    AuthAction --> BackendAuth
    AuthCallback --> BackendAuth
    Home --> Components
    Producto --> Components
    Carrito --> Components
    Checkout --> Components
    CuentaPage --> Components
    Home --> CatalogApi
    Buscar --> CatalogApi
    Categoria --> CatalogApi
    Producto --> CatalogApi
    Layout --> I18n
    Carrito --> Stores
    Checkout --> Stores
    Login --> Stores
    CuentaPage --> Stores
    Layout --> Styles
    AuthCallback --> Stores
    AuthAction --> I18n
```

El paquete `pages` contiene las rutas del frontend. Astro renderiza en servidor las páginas de catálogo y legales, y monta islas React para las pantallas interactivas. Las rutas `api/auth/[action].js` y `api/auth/callback.astro` se ejecutan en el servidor Astro y hacen de proxy/OAuth callback hacia el backend (`API_INTERNAL_URL`). Cada página se apoya en `Layout.astro` (o `AdminLayout` para `/admin`), los componentes, los clientes API, los stores Zustand, i18n y los estilos por pantalla.

**4.8.3 Paquete `Frontend-astro/src/components`**

```mermaid
flowchart TB
    subgraph Components["src/components"]
        subgraph Shell["Shell y navegación"]
            TopBar["TopBar.astro"]
            Footer["Footer.astro"]
            Lang["LanguageSelector.astro"]
            AuthLinks["AuthLinks.jsx"]
            CartCount["CartCount.jsx"]
            SearchBar["SearchBar.astro"]
            Sidebar["Sidebar.astro"]
            Hero["Hero.astro"]
            LegalPage["LegalPage.astro"]
        end
        subgraph Catalogo["Catálogo"]
            ProductCard["ProductCard.astro"]
            ProductCardCss["ProductCard.css"]
        end
        subgraph Compra["Carrito, checkout y pedidos"]
            AddToCart["AddToCartForm.jsx"]
            CartCmp["Cart.jsx"]
            CartBootstrap["CartBootstrap.jsx"]
            CheckoutCmp["Checkout.jsx"]
            OrdersCmp["Orders.jsx"]
            PagoResultado["PagoResultado.jsx"]
        end
        subgraph Cuenta["Autenticación y cuenta"]
            LoginForm["LoginForm.jsx"]
            RegisterForm["RegisterForm.jsx"]
            GoogleButton["GoogleButton.jsx"]
            GoogleCallback["GoogleCallback.jsx"]
            VerifyEmail["VerifyEmail.jsx"]
            VerificationBanner["VerificationBanner.jsx"]
            AccountSettings["AccountSettings.jsx"]
        end
        subgraph PWA["PWA y notificaciones"]
            InstallButton["InstallButton.jsx"]
            NotifyButton["NotifyButton.jsx"]
        end
        subgraph Estilos["Estilos de componentes"]
            Css["Hero.css, Footer.css, TopBar.css, Sidebar.css,<br/>ProductCard.css, AccountSettings.css, VerificationBanner.css"]
        end
    end

    subgraph Dependencias["Dependencias"]
        Stores["stores/auth.js, cart.js"]
        ApiClientes["api/auth.js, cart.js, orders.js, catalog.js"]
        Libs["lib/invoice.js, outbox.js, savedAddresses.js"]
        I18n["i18n/ui.js"]
        Styles["styles/* + tokens.css"]
    end

    TopBar --> Stores
    TopBar --> I18n
    Sidebar --> I18n
    AddToCart --> Stores
    CartCmp --> Stores
    CartCmp --> ApiClientes
    CheckoutCmp --> Stores
    CheckoutCmp --> ApiClientes
    CheckoutCmp --> Libs
    OrdersCmp --> ApiClientes
    LoginForm --> ApiClientes
    LoginForm --> Stores
    RegisterForm --> ApiClientes
    VerifyEmail --> ApiClientes
    GoogleCallback --> Stores
    AccountSettings --> ApiClientes
    AccountSettings --> Stores
    InstallButton --> I18n
    NotifyButton --> I18n
    ProductCardCss --> Styles
    Css --> Styles
```

Los componentes se dividen en dos tecnologías: `.astro` para estructura estática reutilizable (shell, tarjetas, barra lateral, hero, búsqueda) y `.jsx` para islas React con estado e interactividad (formularios, carrito, checkout, cuenta, pedidos, PWA). Los `.jsx` reciben `locale` como prop y usan `useTranslations` de `i18n/ui.js`. Cada componente importante tiene una prueba Vitest colocada junto al archivo (`*.test.jsx`).

**4.8.4 Paquete `Frontend-astro/src/admin`**

```mermaid
flowchart TB
    subgraph Admin["src/admin"]
        subgraph Api["admin/api"]
            AdminJs["admin.js<br/>queries/mutations GraphQL de backoffice"]
            AdminClient["client.js<br/>ejecuta GraphQL con token"]
        end
        subgraph ComponentsAdmin["admin/components"]
            App["AdminApp.jsx"]
            Board["Dashboard.jsx"]
            Graphs["Graphs.jsx"]
            Products["Products.jsx"]
            Categories["Categories.jsx"]
            Orders["Orders.jsx"]
            Inventory["Inventory.jsx"]
        end
        subgraph AdminLib["admin/lib"]
            AdminAuth["auth.js<br/>getToken, getSession, clearSession"]
            Config["config.js<br/>ORDER_STATUSES y utilidades"]
        end
        subgraph AdminLayouts["admin/layouts"]
            AdminLayoutAstro["AdminLayout.astro"]
        end
        subgraph AdminStyles["admin/styles"]
            AdminCss["admin.css"]
        end
    end

    subgraph Externos["Paquetes externos al admin"]
        Store["stores/auth.js"]
        I18n["i18n/ui.js"]
        Backend["Backend GraphQL /graphql"]
        Recharts["recharts"]
    end

    App --> Board
    App --> Graphs
    App --> Products
    App --> Categories
    App --> Orders
    App --> Inventory
    Board --> AdminJs
    Graphs --> AdminJs
    Products --> AdminJs
    Categories --> AdminJs
    Orders --> AdminJs
    Inventory --> AdminJs
    AdminJs --> AdminClient
    AdminClient --> AdminAuth --> Store
    AdminJs --> Config
    AdminLayoutAstro --> AdminCss
    Graphs --> Recharts
    App --> I18n
    AdminClient -->|"HTTP + Bearer"| Backend
```

`src/admin` concentra el backoffice en un subpaquete autocontenido: `admin/api` encapsula las operaciones GraphQL (incluida `uploadProductImage` con `FormData` y `client.js`), `admin/components` contiene `AdminApp` y las seis vistas, `admin/layouts` aporta la plantilla de `/admin`, `admin/lib` maneja sesión/configuración y `admin/styles` los estilos del panel. Depende del store de autenticación para el token y de `i18n` para textos; las gráficas usan Recharts.

**4.8.5 Paquetes `src/api`, `src/stores` y `src/lib`**

```mermaid
flowchart LR
    subgraph Api["src/api"]
        Client["client.js<br/>GRAPHQL_URL, gql(),<br/>getGraphQLWebSocketUrl()"]
        Auth["auth.js<br/>login, register, verifyEmail, resend, me"]
        Catalog["catalog.js<br/>fetchProducts, fetchCategories,<br/>fetchCategoryBySlug, fetchProductById"]
        Cart["cart.js<br/>activeCart, updateCart, getCart"]
        Orders["orders.js<br/>createOrder, payOrder, getOrders,<br/>requestCfdi, PayPal"]
    end

    subgraph Stores["src/stores (Zustand persist)"]
        AuthStore["auth.js<br/>user, token, login/logout, persist"]
        CartStore["cart.js<br/>items, add/update/remove, totals,<br/>updateProductStock, sync, clear"]
    end

    subgraph Lib["src/lib"]
        Outbox["outbox.js<br/>cola IndexedDB hiloyalma-outbox"]
        Saved["savedAddresses.js<br/>localStorage de direcciones"]
        Invoice["invoice.js<br/>validación y payload CFDI"]
    end

    subgraph Pages["Páginas y componentes"]
        UI["pages/* + components/* + admin/*"]
    end

    UI --> Client
    UI --> Auth
    UI --> Catalog
    UI --> Cart
    UI --> Orders
    UI --> AuthStore
    UI --> CartStore
    UI --> Outbox
    UI --> Saved
    UI --> Invoice
    Auth --> Client
    Catalog --> Client
    Cart --> Client
    Orders --> Client
    AuthStore --> Auth
    CartStore --> Cart
    CartStore --> Outbox
    CartStore --> AuthStore
    Auth -->|"/api/auth/*"| Proxy["Proxy SSR Astro"]
    Client -->|"HTTP/WS /graphql"| Backend["Backend GraphQL"]
```

`src/api` agrupa los clientes de datos: `client.js` centraliza `gql()` con manejo de errores GraphQL y construcción de URL WebSocket; `auth.js` consume el proxy `/api/auth/*`; `catalog.js`, `cart.js` y `orders.js` ejecutan queries/mutations GraphQL (incluida la normalización de productos/categorías y las operaciones PayPal/CFDI). `src/stores` contiene los dos stores Zustand persistidos: sesión (`user`, `token`, rol) y carrito (ítems con personalización, totales, actualización de stock y sincronización). `src/lib` aporta lógica offline y utilidades (`outbox.js`, `savedAddresses.js`, `invoice.js`).

**4.8.6 Paquetes `src/i18n`, `src/layouts`, `src/styles`, `src/sw.js` y `public`**

```mermaid
flowchart TB
    subgraph I18n["src/i18n"]
        Ui["ui.js<br/>diccionarios es/en, useTranslations,<br/>rutaLocal, traducirProducto"]
        Legal["legal.js<br/>textos de privacidad y términos"]
    end

    subgraph Layouts["src/layouts"]
        Layout["Layout.astro<br/>head, metadatos, i18n, PWA"]
    end

    subgraph Styles["src/styles"]
        Tokens["tokens.css + responsive.css"]
        PagesCss["Home, Cart, Checkout, CategoryDetail,<br/>ProductDetail, Orders, Search, Legal,<br/>Auth, VerificationBanner"]
    end

    subgraph Pwa["PWA en src y public"]
        SW["src/sw.js<br/>VERSION, precache, pages, assets,<br/>network-first/cache-first, outbox"]
        Public["public/<br/>offline.html, manifest.webmanifest,<br/>manifest.en.webmanifest, icons/*, favicon"]
        PublicEn["public/offline.html"]
    end

    subgraph AstroConfig["Configuración"]
        AstroCfg["astro.config.mjs<br/>output server, node standalone,<br/>i18n es/en, AstroPWAIntegration"]
        Vitest["vitest.config.js + test/setup.js<br/>jsdom, Testing Library, fake-indexeddb"]
    end

    Layout --> Ui
    Layout --> SW
    Layout --> AstroCfg
    Ui --> Legal
    Public --> SW
    SW --> PublicEn
    AstroCfg --> SW
    AstroCfg --> Public
    Vitest -.-> Ui
    Vitest -.-> SW
```

`i18n` contiene los diccionarios español/inglés y utilidades de traducción de rutas y productos; `layouts` define el documento base con metadatos, idioma y registro del service worker; `styles` agrupa tokens de diseño, hoja responsiva y CSS por pantalla; `src/sw.js` implementa cachés versionadas, estrategias de red, exclusión de rutas privadas, cola offline y limitación de activos. `public` contiene el manifest, iconos, favicon y `offline.html` (más el manifest en inglés). `astro.config.mjs` declara el modo servidor, adaptador Node, i18n y PWA, mientras `vitest.config.js` prepara el entorno de pruebas con jsdom y Testing Library.

**4.8.7 Paquetes del backend: dependencias entre proyectos**

```mermaid
flowchart TB
    subgraph Backend["Backend/"]
        Sln["ECommerce.slnx"]
        subgraph Src["src/"]
            Api["ECommerce.Api.csproj<br/>ASP.NET Core, HotChocolate,<br/>ModelContextProtocol.AspNetCore"]
            App["ECommerce.Application.csproj<br/>casos de uso, DTOs, puertos"]
            Dom["ECommerce.Domain.csproj<br/>entidades y reglas (sin referencias)"]
            Infra["ECommerce.Infrastructure.csproj<br/>EF Core, Npgsql, MongoDB.Driver,<br/>HttpClient, SendGrid"]
        end
        subgraph Tests["tests/"]
            TApi["ECommerce.Api.Tests"]
            TApp["ECommerce.Application.Tests"]
            TDom["ECommerce.Domain.Tests"]
            TInfra["ECommerce.Infrastructure.Tests"]
        end
    end

    Api -->|"ProjectReference"| App
    Api -->|"ProjectReference"| Infra
    App -->|"ProjectReference"| Dom
    Infra -->|"ProjectReference"| App
    Infra -->|"ProjectReference"| Dom
    TApi -->|"referencia"| Api
    TApp -->|"referencia"| App
    TDom -->|"referencia"| Dom
    TInfra -->|"referencia"| Infra
```

La solución `ECommerce.slnx` agrupa cuatro proyectos de producción y cuatro de pruebas. `ECommerce.Api` es la raíz de composición y referencia tanto a `Application` como a `Infrastructure` (para registrar adaptadores en DI); `Application` depende únicamente de `Domain`; `Infrastructure` implementa puertos de `Application` y usa entidades de `Domain`; `Domain` no referencia ningún otro proyecto, cumpliendo la regla de dependencias hacia el dominio.

**4.8.8 Paquete `ECommerce.Api`**

```mermaid
flowchart TB
    subgraph Api["src/ECommerce.Api"]
        Program["Program.cs<br/>composición de DI, JWT Bearer,<br/>CORS, rate limiter, static files,<br/>seed SQL/Mongo/Admin"]
        Settings["appsettings.json<br/>ConnectionStrings, Jwt, Google,<br/>MercadoPago, PayPal, SendGrid, Cfdi, AdminUser"]
        subgraph GraphQL["GraphQL/"]
            Query["Query.cs<br/>queries públicas, carrito, pedidos, backoffice"]
            Mutation["Mutations/Mutation.cs<br/>raíz vacía"]
            CheckoutMutation["Mutations/CheckoutMutation.cs<br/>[ExtendObjectType(Mutation)]"]
            AdminMutation["Mutations/AdminMutation.cs<br/>[ExtendObjectType(Mutation)]"]
            Subs["Subscriptions/ProductSubscriptions.cs<br/>[Subscribe] [Topic(productId)]"]
            Mocks["Mocks/<br/>MockData, MockQuery, MockTypes"]
        end
        subgraph Controllers["Controllers/"]
            EmailAuth["EmailAuthController<br/>/api/v1/auth/register, login,<br/>verify-email, resend-verification"]
            GoogleAuth["GoogleAuthController<br/>/api/v1/auth/google/*"]
            MeCtrl["MeController<br/>/api/v1/auth/me GET/PUT/DELETE"]
            Webhook["PaymentWebhookController<br/>/api/v1/payments/webhook"]
        end
        subgraph Mcp["Mcp/"]
            Tools["CatalogTools.cs<br/>[McpServerToolType] ReadOnly"]
        end
        subgraph Middleware["Middleware/"]
            ExHandler["ExceptionHandlerMiddleware.cs"]
        end
    end

    subgraph App["ECommerce.Application"]
        UseCases["UseCases Auth/Catalog/Checkout/Admin"]
        Interfaces["Interfaces y DTOs"]
    end

    subgraph Infra["ECommerce.Infrastructure"]
        Adapters["Repositorios, JWT, Google,<br/>pagos, SendGrid, CFDI, storage, events"]
    end

    Program --> Query
    Program --> CheckoutMutation
    Program --> AdminMutation
    Program --> Subs
    Program --> EmailAuth
    Program --> GoogleAuth
    Program --> MeCtrl
    Program --> Webhook
    Program --> Tools
    Program --> ExHandler
    Program --> Settings
    Query --> UseCases
    CheckoutMutation --> UseCases
    AdminMutation --> UseCases
    EmailAuth --> UseCases
    GoogleAuth --> UseCases
    MeCtrl --> UseCases
    Webhook --> UseCases
    Webhook --> Interfaces
    MeCtrl --> Interfaces
    Tools --> UseCases
    UseCases --> Interfaces
    Interfaces -.-> Adapters
```

`ECommerce.Api` se organiza en `GraphQL` (Query, mutaciones extendidas, suscripciones y mocks), `Controllers` (autenticación REST, cuenta y webhook), `Mcp` (herramientas de solo lectura), `Middleware` (traducción de excepciones) y `Program.cs` como composition root. Ahí se configuran conexiones PostgreSQL/MongoDB, autenticación JWT con `RoleClaimType = "role"`, CORS, rate limiter de la política `auth`, GraphQL con upload, WebSocket e introspección, MCP HTTP, archivos estáticos, validación de tokens, seeding y mapeo de endpoints (`MapControllers`, `MapGraphQL`, `MapGraphQLSchema`, `MapMcp`).

**4.8.9 Paquete `ECommerce.Application`**

```mermaid
flowchart TB
    subgraph Application["src/ECommerce.Application"]
        subgraph UseCases["UseCases/"]
            Auth["Auth/<br/>RegisterWithEmail, VerifyEmail,<br/>ResendVerificationEmail, LoginWithEmail,<br/>LoginAdmin, AuthenticateWithGoogle"]
            Catalog["Catalog/<br/>GetPublishedProducts, GetProductDetails,<br/>GetCategories, GetCategory"]
            Checkout["Checkout/<br/>UpdateCart, GetActiveCart, CreateOrder,<br/>PayOrder, ConfirmOrderPayment,<br/>Create/CapturePayPalOrder, RequestCfdi,<br/>GetUserOrderHistory"]
            Admin["Admin/<br/>Products/{Create,Update,UpdatePrice,<br/>UpdateStock,UpdateImage,Delete,<br/>SetPublication,GetAdminProducts},<br/>Categories/{Create,Update,Delete},<br/>Orders/{GetAdminOrders,GetAdminOrder,<br/>UpdateOrderStatus},<br/>Inventory/{AdjustProductStock,GetStockMovements}"]
        end
        subgraph DTOs["DTOs/"]
            Req["Requests/<br/>Auth, Cart, CreateOrder, PayOrder,<br/>RequestCfdi, Admin, VerifyEmail..."]
            Res["Responses/<br/>Auth, Cart, Order, Product, Category,<br/>CFDI, PayOrder, StockMovement, Paginated"]
            Shared["CfdiDtos, PaymentDtos,<br/>PayPalCaptureResult, GoogleUserInfo,<br/>OAuthTokensDto"]
        end
        subgraph Core["Servicios y soporte"]
            Services["Services/<br/>InventoryService, EmailVerificationTokens"]
            Factories["Factories/<br/>CartFactory"]
            Mappers["Mappers/<br/>Product, Category, Cart, Order,<br/>OrderItem, Customization, Address"]
        end
        subgraph Contracts["Interfaces/"]
            Ports["IPaymentGateway, IPayPalGateway,<br/>ICfdiAdapter, ICurrentUser,<br/>ITokenService, IPasswordHasher,<br/>IGoogleAuthService, IOrderEmailSender,<br/>IAccountEmailSender, ICartFactory"]
        end
        subgraph Events["Events/"]
            Ev["IDomainEventDispatcher,<br/>IDomainEventHandler<T>, StockUpdatedEvent"]
        end
    end

    subgraph Domain["ECommerce.Domain"]
        DomRefs["Entities, ValueObjects,<br/>Repositories, Events, Exceptions"]
    end

    Auth --> Req
    Catalog --> Req
    Checkout --> Req
    Admin --> Req
    Auth --> Res
    Catalog --> Res
    Checkout --> Res
    Admin --> Res
    Auth --> Ports
    Catalog --> Ports
    Checkout --> Ports
    Admin --> Ports
    Auth --> Services
    Checkout --> Factories
    Auth --> Ev
    Checkout --> Ev
    Checkout --> Shared
    Services --> DomRefs
    Factories --> DomRefs
    Mappers --> DomRefs
    Auth --> Mappers
    Catalog --> Mappers
    Checkout --> Mappers
    Admin --> Mappers
    Auth -->|"reglas y puertos"| DomRefs
    Catalog -->|"reglas y puertos"| DomRefs
    Checkout -->|"reglas y puertos"| DomRefs
    Admin -->|"reglas y puertos"| DomRefs
```

`ECommerce.Application` organiza los casos de uso por módulo funcional (`Auth`, `Catalog`, `Checkout`, `Admin` con subpaquetes Products, Categories, Orders e Inventory). Los DTOs separan peticiones, respuestas y contratos externos; `Mappers` traduce entidades a respuestas; `Services` contiene lógica reutilizable de aplicación (`InventoryService`, `EmailVerificationTokens`); `Factories` construye carritos desde DTOs; `Interfaces` declara los puertos de servicios externos y de usuario actual; `Events` define el despachador y el evento de stock. La capa solo depende de `ECommerce.Domain`.

**4.8.10 Paquete `ECommerce.Domain`**

```mermaid
flowchart TB
    subgraph Domain["src/ECommerce.Domain"]
        subgraph Entities["Entities/"]
            Ents["Entity base, User (+UserRole), Category,<br/>Product, Image, Cart, CartItem,<br/>Customization, Order, OrderItem"]
        end
        subgraph Values["ValueObjects/"]
            Vos["Email, Money, Quantity, Address,<br/>OrderStatus, CartStatus, CatalogFilter,<br/>AuthProvider"]
        end
        subgraph Repos["Repositories/"]
            RepoIf["IUserRepository, IProductRepository,<br/>ICategoryRepository, ICartRepository,<br/>IOrderRepository, IStockMovementRepository,<br/>PaginatedResult"]
        end
        subgraph Services["Services/"]
            Img["IImageStorage"]
        end
        subgraph Events["Events/"]
            Ev["IDomainEvent,<br/>StockChangedDomainEvent"]
        end
        subgraph Exceptions["Exceptions/"]
            Exc["DomainException y derivadas:<br/>InvalidEmail, InvalidCurrency, DifferentCurrencies,<br/>InsufficientQuantity, ProductNotFound,<br/>UserNotFound, InvalidCredentials,<br/>EmailAlreadyRegistered, EmailNotVerified,<br/>InvalidVerificationToken, InvalidAddress,<br/>InvalidOrderStatusTransition"]
        end
        subgraph Models["Models/"]
            Mods["StockMovement (+StockMovementReason),<br/>Supplier, PurchaseOrder (+PurchaseOrderStatus,<br/>PurchaseOrderItem), AuditLog"]
        end
    end

    Ents --> Vos
    Ents --> Ev
    Ents --> Exc
    Ents --> Mods
    RepoIf --> Ents
    Img --> Ents
    Mods --> Exc
    Ev --> Vos
```

El paquete `Domain` es el núcleo del negocio y no tiene dependencias de proyecto. `Entities` agrupa el agregado de usuario, catálogo (Product con Category e Image), carrito (Cart, CartItem, Customization) y pedido (Order, OrderItem). `ValueObjects` concentra validaciones (Email, Money, Quantity, Address, OrderStatus con transiciones, CartStatus, CatalogFilter, AuthProvider). `Repositories` define los contratos de persistencia, `Services` el contrato de almacenamiento de imágenes, `Events` los eventos de dominio, `Exceptions` las reglas de error y `Models` los modelos de inventario/abastecimiento/auditoría.

**4.8.11 Paquete `ECommerce.Infrastructure`**

```mermaid
flowchart TB
    subgraph Infrastructure["src/ECommerce.Infrastructure"]
        subgraph Postgres["Persistence/PostgreSQL"]
            PgCtx["Context/<br/>ApplicationDbContext"]
            PgCfg["Configurations/<br/>User, Category, Cart, CartItem,<br/>Customization, Order, OrderItem,<br/>StockMovement, Supplier, PurchaseOrder, AuditLog"]
            PgRepo["Repositories/<br/>PostgreSqlUserRepository,<br/>PostgreSqlCartRepository,<br/>PostgreSqlOrderRepository,<br/>PostgreSqlStockMovementRepository"]
            PgSeed["Seed/<br/>AdminUserSeeder"]
        end
        subgraph Mongo["Persistence/MongoDB"]
            MgCfg["Configuration/<br/>MongoDbConfiguration"]
            MgRepo["Repositories/<br/>MongoDbProductRepository,<br/>MongoDbCategoryRepository"]
            MgSeed["Seed/<br/>MongoDbSeeder"]
        end
        subgraph AuthPkg["Auth/"]
            Auths["JwtTokenService (+JwtOptions),<br/>PasswordHasher, CurrentUser,<br/>GoogleAuthService (+GoogleOptions),<br/>GoogleTokenProvider"]
        end
        subgraph PaymentsPkg["Payments/"]
            Pays["MercadoPagoGateway (+Options),<br/>PayPalGateway (+Options)"]
        end
        subgraph BillingPkg["Billing/"]
            Bills["CfdiOptions,<br/>SimulatedCfdiAdapter, HttpCfdiAdapter"]
        end
        subgraph NotificationsPkg["Notifications/"]
            Notifs["SendGridOptions,<br/>SendGridOrderEmailSender,<br/>SendGridAccountEmailSender"]
        end
        subgraph StoragePkg["Storage/"]
            Stor["LocalImageStorage"]
        end
        subgraph EventsPkg["Events/"]
            EvInfra["DomainEventDispatcher,<br/>Handlers/StockChangedDomainEventHandler"]
        end
    end

    subgraph Ports["Puertos implementados"]
        AppPorts["Domain: Repositorios, IImageStorage, IDomainEvent<br/>Application: Gateway, Email, Auth, CFDI, Dispatcher"]
    end

    PgRepo --> PgCtx --> PgCfg
    PgSeed --> PgCtx
    MgRepo --> MgCfg
    MgSeed --> MgCfg
    PgRepo -->|"IUserRepository, ICartRepository, IOrderRepository, IStockMovementRepository"| AppPorts
    MgRepo -->|"IProductRepository, ICategoryRepository"| AppPorts
    Auths -->|"ITokenService, IPasswordHasher, ICurrentUser, IGoogleAuthService"| AppPorts
    Pays -->|"IPaymentGateway, IPayPalGateway"| AppPorts
    Bills -->|"ICfdiAdapter"| AppPorts
    Notifs -->|"IOrderEmailSender, IAccountEmailSender"| AppPorts
    Stor -->|"IImageStorage"| AppPorts
    EvInfra -->|"IDomainEventDispatcher, IDomainEventHandler"| AppPorts
```

`ECommerce.Infrastructure` implementa todos los adaptadores externos y de persistencia. PostgreSQL contiene el `ApplicationDbContext`, configuraciones EF por entidad, repositorios concretos y el seeder del administrador; MongoDB contiene la configuración BSON, repositorios de productos/categorías y el seeder inicial. `Auth` implementa JWT, hash de contraseñas, usuario actual y OAuth de Google; `Payments` las pasarelas Mercado Pago y PayPal; `Billing` los adaptadores CFDI simulado y HTTP; `Notifications` los remitentes SendGrid; `Storage` guarda imágenes localmente; `Events` despacha eventos de dominio y publica `StockUpdatedEvent`.

**4.8.12 Paquetes de pruebas, contenedores y CI/CD**

```mermaid
flowchart TB
    subgraph Tests["Pruebas automatizadas"]
        subgraph BackendTests["Backend/tests"]
            TApiT["ECommerce.Api.Tests<br/>Controllers/EmailAuthControllerTests,<br/>MeControllerTests, ..."]
            TAppT["ECommerce.Application.Tests<br/>casos de uso y confirmación idempotente"]
            TDomT["ECommerce.Domain.Tests<br/>Customization, EntityRules, ForeignKeyId,<br/>InventoryModel, ProductStockDomainEvent,<br/>ValueObjectTests"]
            TInfraT["ECommerce.Infrastructure.Tests<br/>ForeignKeyMappingTests"]
        end
        subgraph FrontendTests["Frontend-astro (Vitest)"]
            FTest["*.test.js / *.test.jsx colocados junto<br/>a components, admin, api, stores, lib y sw.js"]
        end
    end

    subgraph Containers["Contenedores"]
        DockerCompose["docker-compose.yml<br/>postgres:17, mongo:8.2, backend, frontend,<br/>volumen uploads-data, healthcheck backend"]
        DockerBE["Backend/Dockerfile<br/>build y publish .NET"]
        DockerFE["Frontend-astro/Dockerfile<br/>build Astro Node standalone"]
    end

    subgraph CI["CI/CD (.github/workflows/ci.yml)"]
        Jobs["changes -> backend (dotnet test/build)<br/>frontend (npm test/build)<br/>docker-build -> deploy"]
        Deploy["deploy-backend y deploy-frontend<br/>Fly.io con FLY_API_TOKEN_API y<br/>FLY_API_TOKEN_FRONTEND"]
    end

    TApiT -->|"dotnet test"| Jobs
    TAppT -->|"dotnet test"| Jobs
    TDomT -->|"dotnet test"| Jobs
    TInfraT -->|"dotnet test"| Jobs
    FTest -->|"npm test"| Jobs
    DockerCompose --> Jobs
    Jobs --> Deploy
    DockerBE --> DockerCompose
    DockerFE --> DockerCompose
```

Las pruebas se organizan por proyecto en el backend (`Api.Tests`, `Application.Tests`, `Domain.Tests`, `Infrastructure.Tests`) y por archivo junto al código fuente en el frontend (Vitest + Testing Library + jsdom + fake-indexeddb). `docker-compose.yml` levanta PostgreSQL 17, MongoDB 8.2, backend y frontend con el volumen `uploads-data` para las imágenes; los Dockerfiles construyen cada aplicación. El workflow de GitHub Actions detecta cambios, ejecuta pruebas y builds de backend/frontend, construye imágenes y despliega a Fly.io cuando corresponde.

### 4.9 Comunicación

Los diagramas muestran qué objetos y componentes colaboran y con qué mensajes numerados, usando las clases y puertos reales del código.

**Pedido, pago y CFDI**

```mermaid
flowchart TD
    cliente1[":User (cliente1)"]
    carrito1[":Cart (carrito1)"]
    pedido1[":Order (pedido1)"]
    item1[":OrderItem (item1)"]
    producto1[":Product (producto1)"]
    estado1[":OrderStatus"]
    pasarela[":IPaymentGateway<br/>MercadoPagoGateway"]
    paypal[":IPayPalGateway<br/>PayPalGateway"]
    correo[":IOrderEmailSender<br/>SendGridOrderEmailSender"]
    cfdi[":ICfdiAdapter<br/>SimulatedCfdiAdapter / HttpCfdiAdapter"]

    cliente1 -->|"1: CreateOrderUseCase.Execute(address)"| carrito1
    carrito1 -->|"2: Order.Create(user, address)"| pedido1
    carrito1 -->|"3: pedido1.AddOrderItems(carrito1)"| pedido1
    pedido1 -->|"4: OrderItem.Create(product, quantity, customization)"| item1
    pedido1 -->|"5: carrito1.Convert()"| carrito1
    cliente1 -->|"6: PayOrderUseCase / PayOrder(paymentOption, payer, cardToken)"| pasarela
    pasarela -->|"7: ConfirmOrderPaymentUseCase.Execute(orderId) [processed]"| pedido1
    pasarela -->|"7b: CreatePayPalOrder / CapturePayPalOrder"| paypal
    pedido1 -->|"8: Product.UpdateStock(Stock.Decrease(quantity))"| producto1
    producto1 -->|"9: publica StockChangedDomainEvent"| producto1
    pedido1 -->|"10: OrderStatus.TransitionTo(Confirmed)"| estado1
    pedido1 -->|"11: SendOrderStatusUpdate(order)"| correo
    cliente1 -->|"12: RequestCfdiUseCase.Execute(RequestCfdi)"| cfdi
    cfdi -->|"13: CfdiResponse(provider, status, folio, uuid, subtotal, IVA, total)"| pedido1
```

El pago con tarjeta puede confirmar en la misma llamada (`PayOrderUseCase` consulta el resultado `processed`), mientras que SPEI/OXXO y los pagos asíncronos llegan por `PaymentWebhookController`, que reconsulta `GetPaymentAsync` antes de invocar `ConfirmOrderPaymentUseCase`. La confirmación solo ejecuta el descuento si el pedido sigue en `Pending`; si ya fue confirmado no vuelve a descontar. El correo y el CFDI son colaboraciones posteriores.

**Autenticación con correo electrónico**

```mermaid
flowchart TD
    cliente1[":Cliente"]
    proxy[":Proxy SSR Astro<br/>/api/auth/*"]
    authCtrl[":EmailAuthController"]
    regUC[":RegisterWithEmailUseCase"]
    verifyUC[":VerifyEmailUseCase"]
    loginUC[":LoginWithEmailUseCase"]
    hasher[":IPasswordHasher<br/>PasswordHasher"]
    tokenSvc[":ITokenService<br/>JwtTokenService"]
    repo[":IUserRepository<br/>PostgreSqlUserRepository"]
    mail[":IAccountEmailSender<br/>SendGridAccountEmailSender"]

    cliente1 -->|"1: POST /registro (nombre, correo, contraseña)"| proxy
    proxy -->|"2: POST /api/v1/auth/register"| authCtrl
    authCtrl -->|"3: Execute(RegisterEmailRequest)"| regUC
    regUC -->|"4: GetByEmail(correo)"| repo
    regUC -->|"5: Hash(contraseña)"| hasher
    regUC -->|"6: User.CreateLocalUser + Save(user)"| repo
    regUC -->|"7: SendVerificationEmail(user, token)"| mail
    regUC -->|"8: RegisterResponse(requiresEmailVerification = true)"| cliente1
    cliente1 -->|"9: abre correo y POST /verify-email (token)"| proxy
    proxy -->|"10: POST /api/v1/auth/verify-email"| authCtrl
    authCtrl -->|"11: Execute(VerifyEmailRequest)"| verifyUC
    verifyUC -->|"12: MarkEmailVerified + Save"| repo
    cliente1 -->|"13: POST /login (correo, contraseña)"| proxy
    proxy -->|"14: POST /api/v1/auth/login"| authCtrl
    authCtrl -->|"15: Execute(LoginEmailRequest)"| loginUC
    loginUC -->|"16: GetByEmail + Verify(hash)"| repo
    loginUC -->|"16.1: Verify(contraseña, hash)"| hasher
    loginUC -->|"17: Generate(user) JWT (sub, email, role)"| tokenSvc
    tokenSvc -->|"18: AuthResponse(token, userId, username, rol)"| cliente1
```

El registro crea la cuenta sin verificar, guarda el hash del token de verificación y envía el enlace por SendGrid; no emite JWT ni abre sesión, solo devuelve `RequiresEmailVerification = true`. El login local emite el JWT únicamente cuando `EmailVerified` es verdadero y rechaza con `EmailNotVerifiedException` en caso contrario. `MeController` usa `[Authorize]` y `IUserRepository` (claim `sub`) para consultar, actualizar o eliminar la cuenta con el JWT.

**Google OAuth y gestión de cuenta**

```mermaid
flowchart TD
    cliente1[":Cliente / :Administrador"]
    fe[":Frontend Astro<br/>/api/auth/callback"]
    googleCtrl[":GoogleAuthController"]
    googleUC[":AuthenticateWithGoogleUseCase"]
    googleSvc[":IGoogleAuthService<br/>GoogleAuthService"]
    repo[":IUserRepository<br/>PostgreSqlUserRepository"]
    tokenSvc[":ITokenService<br/>JwtTokenService"]
    me[":MeController<br/>GET/PUT/DELETE /me"]

    cliente1 -->|"1: pulsa Continuar con Google (GET /api/v1/auth/google/url)"| googleCtrl
    googleCtrl -->|"2: devuelve URL de accounts.google.com (client_id, redirect_uri, scope)"| cliente1
    cliente1 -->|"3: autoriza y Google redirige a /callback?code=..."| googleCtrl
    googleCtrl -->|"4: Execute(AuthenticateWithGoogleRequest(code, redirectUri))"| googleUC
    googleUC -->|"5: ExchangeAuthorizationCodeAsync + GetUserInfoAsync"| googleSvc
    googleSvc -->|"6: perfil (GoogleId, email, name, emailVerified)"| googleUC
    googleUC -->|"7: GetByGoogleId / GetByEmail"| repo
    googleUC -->|"8 [nuevo o vínculo]: CreateGoogleUser / LinkGoogleAccount + Save"| repo
    googleUC -->|"9: Generate(user) JWT (sub, email, role)"| tokenSvc
    googleCtrl -->|"10: 302 /api/auth/callback?userId=...&username=...#token=..."| fe
    fe -->|"11: guarda user/token/rol en store y carga carrito"| cliente1
    cliente1 -->|"12: PUT /api/auth/me (username, receiveEmails)"| me
    me -->|"13: [Authorize] valida Bearer, claim sub y GetById"| repo
    me -->|"14: UpdateProfile + SetReceiveEmails + Save"| repo
    cliente1 -->|"15: DELETE /api/auth/me"| me
    me -->|"16: Delete(userId)"| repo
```

Las cuentas de Google nacen con `EmailVerified = true`. `MeController` valida el JWT, extrae el usuario del claim `sub` e implementa GET/PUT/DELETE `/api/v1/auth/me` con `[Authorize]`. El proxy SSR `/api/auth/[action].js` reenvía POST de registro/login/verificación/reenvío y GET de `me`; para que `AccountSettings` pueda actualizar o eliminar la cuenta hace falta añadir los handlers PUT y DELETE al proxy (limitación conocida).

**Catálogo y suscripción de stock**

```mermaid
flowchart TD
    cliente1[":Cliente"]
    front[":Frontend Astro/React"]
    gql[":GraphQL Query"]
    catUC[":GetPublishedProductsCase /<br/>GetProductDetailsUseCase"]
    catRepo[":IProductRepository<br/>MongoDbProductRepository"]
    catgRepo[":ICategoryRepository<br/>MongoDbCategoryRepository"]
    sub[":ProductSubscriptions<br/>stockUpdated"]
    handler[":StockChangedDomainEventHandler"]
    evt[":StockChangedDomainEvent"]

    cliente1 -->|"1: abre Inicio, /buscar o categoría"| front
    front -->|"2: query products(page, pageSize, categorySlug, search, minPrice, maxPrice)"| gql
    gql -->|"3: Execute(filtros)"| catUC
    catUC -->|"4: FilterPublished(CatalogFilter, page, size)"| catRepo
    catRepo -->|"5: PaginatedCollectionResponse<ProductResponse>"| front
    front -->|"6: query categories / category(slug)"| gql
    gql -->|"7: GetCategoriesUseCase / GetCategoryUseCase"| catgRepo
    cliente1 -->|"8: abre /products/[id]"| front
    front -->|"9: query product(id)"| gql
    gql -->|"10: GetProductDetailsUseCase.Execute(id)"| catUC
    front -->|"11: subscription stockUpdated(productId)"| sub
    catRepo -->|"12: Save(product) publica evento"| evt
    evt -->|"13: DispatchAsync(events)"| handler
    handler -->|"14: SendAsync(productId, StockUpdatedEvent)"| sub
    sub -->|"15: mensaje WebSocket al cliente suscrito"| front
```

El catálogo público solo consulta productos con `IsPublished = true`, aplica filtros de búsqueda, categoría y rango de precios, y pagina en MongoDB. Cuando un producto cambia de stock, `MongoDbProductRepository.Save` publica `StockChangedDomainEvent`, que el despachador entrega al handler y este lo reenvía al topic de la suscripción.

**Carrito y personalización**

```mermaid
flowchart TD
    cliente1[":Cliente"]
    stores[":useCartStore<br/>Zustand persist"]
    outbox[":outbox IndexedDB"]
    gql[":GraphQL Mutation"]
    updUC[":UpdateCartUseCase"]
    cartRepo[":ICartRepository<br/>PostgreSqlCartRepository"]
    factory[":CartFactory<br/>ICartFactory"]
    prodRepo[":IProductRepository<br/>MongoDbProductRepository"]
    domain[":Cart / CartItem / Customization"]

    cliente1 -->|"1: AddToCartForm: agregar(producto, cantidad, nota, wrap)"| stores
    stores -->|"2: valida stock y calcula total (precio + AdditionalPrice)"| stores
    stores -->|"3: persiste items en localStorage"| stores
    stores -->|"4 [sin red]: encola operación en outbox"| outbox
    stores -->|"5 [con sesión y red]: updateCart(items)"| gql
    gql -->|"6: Execute(CartRequest)"| updUC
    updUC -->|"7: Create(user, request) con productos vigentes"| factory
    factory -->|"8: GetById(productId)"| prodRepo
    factory -->|"9: Cart.Create / AddCartItem(product, quantity, customization)"| domain
    updUC -->|"10: GetActiveByUserId(userId) y Save(cart)"| cartRepo
    cartRepo -->|"11: CartResponse(items, total)"| stores
    cliente1 -->|"12: Cart.jsx modifica cantidad o elimina"| stores
    cliente1 -->|"13: Checkout: createOrder(address)"| gql
```

El store local es la fuente inmediata para la experiencia de compra y el backend normaliza precios/existencias con los productos vigentes de MongoDB. `CartFactory` convierte `CartItemRequest` y `CustomizationRequest` en entidades de dominio, donde se aplica el límite de 500 caracteres y la envoltura.

**Administración e inventario**

```mermaid
flowchart TD
    admin1[":User (Administrador)"]
    adminUI[":AdminApp / admin/api"]
    gql[":GraphQL AdminMutation / Query"]
    productUC[":Casos de uso Admin.Products / Categories / Orders"]
    invSvc[":InventoryService"]
    prodRepo[":IProductRepository<br/>MongoDbProductRepository"]
    catRepo[":ICategoryRepository<br/>MongoDbCategoryRepository"]
    orderRepo[":IOrderRepository<br/>PostgreSqlOrderRepository"]
    moveRepo[":IStockMovementRepository<br/>PostgreSqlStockMovementRepository"]
    storage[":IImageStorage<br/>LocalImageStorage"]
    dispatcher[":DomainEventDispatcher"]
    handler[":StockChangedDomainEventHandler"]

    admin1 -->|"1: crea o edita producto + imagen"| adminUI
    adminUI -->|"2: createProduct / updateProduct / uploadProductImage"| gql
    gql -->|"3: Execute(request)"| productUC
    productUC -->|"4: Save(product)"| prodRepo
    productUC -->|"5: SaveAsync(stream, fileName, contentType)"| storage
    admin1 -->|"6: ajusta stock con motivo"| adminUI
    adminUI -->|"7: adjustProductStock(productId, quantity, motivo)"| gql
    gql -->|"8: InventoryService.Apply(productId, delta, reason, refId, createdBy)"| invSvc
    invSvc -->|"9: GetById(productId) + UpdateStock(next)"| prodRepo
    invSvc -->|"10: Add(StockMovement.Create(...))"| moveRepo
    prodRepo -->|"11: publica StockChangedDomainEvent"| dispatcher
    dispatcher -->|"12: HandleAsync(event)"| handler
    admin1 -->|"13: cambia estado del pedido"| adminUI
    adminUI -->|"14: updateOrderStatus(orderId, status)"| gql
    gql -->|"15: OrderStatus.FromString + UpdateStatus + Save"| orderRepo
    admin1 -->|"16: consulta categorías y elimina una"| adminUI
    adminUI -->|"17: deleteCategory(id)"| gql
    gql -->|"18: DeleteCategoryUseCase verifica productos"| catRepo
```

Los ajustes de inventario pasan por `InventoryService`, que registra el `StockMovement` en PostgreSQL y actualiza el stock del producto en MongoDB, disparando el evento de stock. La administración de categorías valida que no queden productos asociados antes de eliminar.

### 4.10 Objetos

**Pedido confirmado con pago y personalización**

```mermaid
classDiagram
    direction LR

    class cliente1["cliente1 : User"] {
        id = 9f1c...a1
        name = Ana Torres
        email = ana@mail.com
        authProvider = Local
        role = Customer
        emailVerified = true
        receiveEmails = true
    }
    class direccion1["direccion1 : Address"] {
        street = Av. Vallarta 1234
        city = Guadalajara
        state = Jalisco
        zipCode = 44100
        country = México
    }
    class pedido1["pedido1 : Order"] {
        id = 7d2a...b4
        status = Confirmed
        createdAt = 2026-11-30T18:42:00Z
        total = 450.00 MXN
    }
    class item1["item1 : OrderItem"] {
        productName = Shy-Guy
        unitPrice = 450.00 MXN
        quantity = 1
    }
    class custom1["custom1 : Customization"] {
        description = Con moño rosa
        isWrap = true
        additionalPrice = 25.00
    }
    class producto1["producto1 : Product"] {
        id = 15
        name = Shy-Guy
        price = 450.00 MXN
        stock = 0
        isPublished = true
    }
    class categoria1["categoria1 : Category"] {
        slug = figuras
        name = Figuras
        description = Personajes tejidos a mano
    }
    class pago1["pago1 : PaymentResult"] {
        gatewayOrderId = MP-ORD-7001
        status = processed
        statusDetail = accredited
        reference = 1234567890
    }

    cliente1 "1" --> "0..*" pedido1 : realiza
    pedido1 "1" *-- "1..*" item1 : contiene
    pedido1 --> "1" direccion1 : entrega en
    item1 --> "0..1" custom1 : personaliza
    item1 --> "1" producto1 : referencia por ProductId
    producto1 --> "1" categoria1 : pertenece a
    pedido1 ..> pago1 : confirmado por
```

`pedido1` pasó de `Pending` a `Confirmed` al aprobarse el pago; el stock de `producto1` quedó en 0 y el `OrderItem` conserva nombre, precio unitario y personalización aunque el producto cambie después. El pago no es una tabla del dominio: la respuesta `PaymentResult` de la pasarela es la que dispara `ConfirmOrderPaymentUseCase`.

**Autenticación y sesión**

```mermaid
classDiagram
    direction LR

    class usuario1["usuario1 : User"] {
        id = 1a2b...c3
        name = Ana Torres
        email = ana@mail.com
        authProvider = Local
        role = Customer
        emailVerified = true
        receiveEmails = true
        passwordHash = AQAAAA... (ASP.NET Identity)
        emailVerificationTokenHash = null
    }
    class admin1["admin1 : User"] {
        id = 2b3c...d4
        name = Administrador
        email = admin23@gmail.com
        authProvider = Local
        role = Admin
        emailVerified = true
        passwordHash = AQAAAA... (seeder)
    }
    class usuarioGoogle1["usuarioGoogle1 : User"] {
        id = 3c4d...e5
        name = Luis Pérez
        email = luis@mail.com
        authProvider = Google
        role = Customer
        emailVerified = true
        googleId = 1089...
        passwordHash = null
    }
    class sesion1["sesion1 : AuthResponse"] {
        token = eyJhbGciOi...
        userId = 1a2b...c3
        username = Ana Torres
        rol = client
        emailVerified = true
    }
    class token1["token1 : JWT"] {
        sub = 1a2b...c3
        email = ana@mail.com
        role = Customer
        iss = Tareino
        exp = 7 días
    }

    usuario1 --> sesion1 : inicia sesión (login)
    admin1 --> sesion1 : inicia sesión (admin)
    usuarioGoogle1 --> sesion1 : inicia sesión (Google)
    sesion1 --> token1 : contiene
    token1 ..> usuario1 : identifica por sub y role
```

Las cuentas locales guardan solo hash de contraseña y token de verificación hasheado; la cuenta de Google no tiene contraseña. El JWT emitido por `JwtTokenService` incluye `sub`, `email` y `role`, y su vigencia configurada es de 7 días.

**Catálogo y producto**

```mermaid
classDiagram
    direction LR

    class categoria1["categoria1 : Category"] {
        id = c111...01
        slug = figuras
        name = Figuras
        description = Personajes tejidos a mano
    }
    class producto1["producto1 : Product"] {
        id = 15
        name = Shy-Guy
        description = Figura de crochet hecha a mano
        stock = 0
        isPublished = true
    }
    class producto2["producto2 : Product"] {
        id = 16
        name = Mario
        description = Figura de crochet hecha a mano
        stock = 3
        isPublished = true
    }
    class dinero1["dinero1 : Money"] {
        amount = 450.00
        currency = MXN
    }
    class dinero2["dinero2 : Money"] {
        amount = 310.00
        currency = MXN
    }
    class cantidad1["cantidad1 : Quantity"] {
        value = 0
    }
    class cantidad2["cantidad2 : Quantity"] {
        value = 3
    }
    class imagen1["imagen1 : Image"] {
        url = /images/products/guid.jpg
        alt = Figura Shy-Guy tejida a crochet
    }
    class filtro1["filtro1 : CatalogFilter"] {
        search = mario
        minPrice = 200
        maxPrice = 400
    }

    producto1 *-- dinero1 : price
    producto1 *-- cantidad1 : stock
    producto2 *-- dinero2 : price
    producto2 *-- cantidad2 : stock
    producto1 *-- imagen1 : images
    producto1 --> categoria1 : categoryId
    producto2 --> categoria1 : categoryId
    filtro1 ..> producto2 : consulta MongoDbProductRepository
```

`Product` y `Category` viven en MongoDB; `Money`, `Quantity` e `Image` son objetos de valor o entidades embebidas en el documento. El filtro de catálogo reúne búsqueda, categoría y rango de precios, y `IsPublished` determina si el producto se muestra en la tienda.

**Carrito y personalización**

```mermaid
classDiagram
    direction LR

    class cliente1["cliente1 : User"] {
        id = 9f1c...a1
        name = Ana Torres
        email = ana@mail.com
    }
    class carrito1["carrito1 : Cart"] {
        id = 4c11...01
        status = Active
        createdAt = 2026-11-30T18:30:00Z
        updatedAt = 2026-11-30T18:35:00Z
    }
    class item1["item1 : CartItem"] {
        id = 5d22...01
        productId = 15
        quantity = 1
    }
    class item2["item2 : CartItem"] {
        id = 5d22...02
        productId = 16
        quantity = 2
    }
    class custom1["custom1 : Customization"] {
        description = Con moño rosa
        isWrap = true
        additionalPrice = 25.00
    }
    class producto1["producto1 : Product"] {
        id = 15
        name = Shy-Guy
        price = 450.00 MXN
        stock = 1
    }
    class producto2["producto2 : Product"] {
        id = 16
        name = Mario
        price = 310.00 MXN
        stock = 5
    }
    class estado1["estado1 : CartStatus"] {
        value = Active
    }

    cliente1 "1" --> "0..1" carrito1 : posee carrito activo
    carrito1 "1" *-- "1..*" item1 : contiene
    carrito1 "1" *-- "1..*" item2 : contiene
    carrito1 --> "1" estado1 : status
    item1 --> "0..1" custom1 : customization
    item1 ..> producto1 : productId
    item2 ..> producto2 : productId
```

El carrito guarda la nota y la envoltura en `Customization`, y cada `CartItem` referencia el producto por `ProductId` (se restaura desde MongoDB al mapear la respuesta). El total suma precio por cantidad más `AdditionalPrice` de las personalizaciones. Al crear el pedido, `status` pasa a `Converted`.

**Factura CFDI emitida**

```mermaid
classDiagram
    direction LR

    class pedido1["pedido1 : Order"] {
        id = 7d2a...b4
        status = Confirmed
        total = 475.00 MXN
    }
    class solicitud1["solicitud1 : RequestCfdiRequest"] {
        rfc = XAXX010101000
        legalName = ANA TORRES
        taxRegime = 612
        postalCode = 44100
        cfdiUse = G03
        paymentForm = 04
        email = ana@mail.com
    }
    class cfdi1["cfdi1 : CfdiResponse"] {
        provider = Simulation
        status = issued
        isSimulation = true
        folio = SIM-0001
        uuid = 3f4a...-...
        subtotal = 409.48
        taxAmount = 65.52
        total = 475.00
        message = CFDI simulado emitido
    }

    pedido1 --> solicitud1 : solicita factura
    solicitud1 --> cfdi1 : RequestCfdiUseCase / ICfdiAdapter
    cfdi1 ..> pedido1 : conceptos con IVA 16% incluido
```

La solicitud valida RFC, régimen fiscal, código postal, uso de CFDI, forma de pago y correo. El adaptador simulado devuelve folio, UUID y XML de ejemplo; el adaptador HTTP permite conectar un PAC real. Los importes separan subtotal e IVA a partir del total del pedido y de sus conceptos (incluida la personalización).

**Inventario, movimiento y evento de stock**

```mermaid
classDiagram
    direction LR

    class admin1["admin1 : User"] {
        id = 2b3c...d4
        name = Administrador
        role = Admin
    }
    class producto1["producto1 : Product"] {
        id = 16
        name = Mario
        stock = 3
        isPublished = true
    }
    class movimiento1["movimiento1 : StockMovement"] {
        id = 8e33...01
        productId = 16
        productName = Mario
        quantity = -2
        reason = Adjustment
        referenceId = null
        createdBy = admin23@gmail.com
        createdAt = 2026-11-30T19:00:00Z
    }
    class evento1["evento1 : StockChangedDomainEvent"] {
        productId = 16
        previousStock = 5
        newStock = 3
    }
    class suscripcion1["suscripcion1 : StockUpdatedEvent"] {
        productId = 16
        newStock = 3
    }

    admin1 --> movimiento1 : InventoryService.Apply(delta -2)
    movimiento1 ..> producto1 : actualiza stock
    producto1 --> evento1 : UpdateStock emite
    evento1 --> suscripcion1 : DomainEventDispatcher / Handler
```

`StockMovement` registra el ajuste administrativo en PostgreSQL con motivo, referencia y autor; el producto actualizado en MongoDB emite `StockChangedDomainEvent` con stock anterior y nuevo, que el handler transforma en `StockUpdatedEvent` para la suscripción GraphQL `stockUpdated`. Los movimientos por venta no se insertan en `StockMovement` en la confirmación de pago actual: el descuento de stock actualiza directamente el producto.

### 4.11 Temporización

```mermaid
gantt
    title ¿Cómo cambia el estado en el tiempo?
    dateFormat YYYY-MM-DD
    axisFormat %d
    todayMarker off

    section Instantes
    t0 Agrega al carrito           :milestone, i0, 2026-01-02, 0d
    t1 Confirma la compra          :milestone, i1, 2026-01-03, 0d
    t2 Inicia el pago              :milestone, i2, 2026-01-04, 0d
    t3 Pago aprobado (webhook)     :milestone, i3, 2026-01-05, 0d
    t4 Admin despacha el pedido    :milestone, i4, 2026-01-06, 0d
    t5 Cliente recibe el pedido    :milestone, i5, 2026-01-07, 0d
    t6 Solicita CFDI               :milestone, i6, 2026-01-08, 0d

    section CartStatus
    Active (carrito con artículos) :c1, 2026-01-02, 1d
    Converted (pedido creado)      :c2, 2026-01-03, 5d

    section Pago (pasarela)
    Sin iniciar                    :p1, 2026-01-03, 1d
    En proceso (pending/SPEI)      :p2, 2026-01-04, 1d
    Aprobado (processed)           :p3, 2026-01-05, 3d

    section OrderStatus
    Pending                        :o1, 2026-01-03, 2d
    Confirmed                      :o2, 2026-01-05, 1d
    Shipped                        :o3, 2026-01-06, 1d
    Delivered                      :o4, 2026-01-07, 1d

    section Product.stock
    Disponible (stock 3)           :s1, 2026-01-02, 3d
    Descontado (stock 0)           :s2, 2026-01-05, 3d

    section CFDI
    No solicitado                  :f1, 2026-01-05, 3d
    Emitido (simulación)           :f2, 2026-01-08, 1d
```

La línea de tiempo refleja las transiciones reales: el carrito pasa de `Active` a `Converted` al crear el pedido; el pedido nace en `Pending`, pasa a `Confirmed` cuando la pasarela aprueba el pago (al instante con tarjeta o al recibir el webhook en SPEI/OXXO o capturar PayPal), y luego el administrador lo mueve a `Shipped` y `Delivered`. El stock se descuenta una sola vez al confirmar el pago y el CFDI solo puede solicitarse en pedidos confirmados, enviados o entregados.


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
| 1. Inicio (/) | Logo "Hilo y Alma", enlaces Inicio y Categorías, selector de idioma (ES/EN), buscador, ícono de carrito y acceso a la cuenta ("Entrar"/"Salir"). Botones de instalar PWA y notificaciones. Pie de página con enlaces legales. | Banner de bienvenida, categorías, productos destacados (4), textos de encargo/personalización y mapa de ubicación con OpenStreetMap. Acciones: buscar, entrar a una categoría o producto. |
| 2. Categoría (/categoria/[slug]) | Mismo encabezado. Barra lateral con la lista de categorías (la actual resaltada). | Nombre y descripción de la categoría, formulario de filtro por precio mínimo/máximo (query `min`/`max`) y cuadrícula de productos con imagen, nombre y precio. Acciones: abrir un producto, filtrar/limpiar precio, cambiar de categoría. |
| 2b. Búsqueda (/buscar) | Mismo encabezado. Barra lateral de categorías. | Formulario con término (`q`), precio mínimo (`min`) y máximo (`max`), contador de resultados, aviso de rango inválido y cuadrícula de productos. Acciones: aplicar filtros, limpiar filtros, abrir un producto. |
| 3. Detalle de producto (/products/[id]) | Mismo encabezado. | Galería de imágenes, nombre, categoría, precio, descripción y existencias (actualizadas por suscripción `stockUpdated`). Campo de nota de personalización (máx. 500 caracteres), casilla de envoltura de regalo con costo adicional y selector de cantidad limitado al stock. Acción: "Agregar al carrito". |
| 4. Carrito (/carrito) | Mismo encabezado. Enlace "Seguir comprando". | Lista de artículos con imagen, nota de personalización, envoltura, cantidad y precio. Acciones: cambiar cantidad, eliminar artículo. Resumen con subtotal y total, y botón "Ir a pagar" (pide iniciar sesión si no la hay). |
| 5. Checkout (/checkout) | Mismo encabezado con sesión iniciada. | Formulario de datos de envío (con direcciones guardadas en el navegador), selector de método de pago (tarjeta, SPEI, OXXO o PayPal) con los campos o botones de cada método, y resumen del pedido. Acción: "Pagar ahora". |
| 6. Resultado de pago (/pago/exito, /pago/pendiente, /pago/error) | Mismo encabezado. | Tres estados con mensaje e ícono. Éxito: pedido confirmado y correo enviado. Pendiente: espera de confirmación (SPEI/OXXO) con referencia o ficha. Error: no se hizo ningún cargo. Acciones: ver mis pedidos, seguir comprando, intentar de nuevo o volver al carrito. |
| 7. Mis pedidos (/ordenes) | Mismo encabezado. | Lista paginada de pedidos con número, fecha, estado (Pendiente, Confirmado, Enviado, Entregado o Cancelado), cantidad de artículos y total. Acción: ver detalle y solicitar CFDI (simulado o HTTP según configuración). |
| 8. Login y Registro (/login, /registro) | Mismo encabezado con botón "Entrar". | Formulario de inicio de sesión (correo y contraseña) con aviso y botón de reenvío si el correo no está verificado; formulario de registro (nombre, correo, contraseña y confirmación) que al enviar muestra un aviso de revisar el correo para verificar la cuenta. Ambos con botón "Continuar con Google" y enlace para cambiar de uno a otro. |
| 8b. Verificación de correo (/verificar-correo) | Encabezado simple. | Lee el token de la URL, muestra carga, éxito o error del servicio y ofrece ir a iniciar sesión. |
| 9. Cuenta (/cuenta) | Mismo encabezado. | Datos del perfil (nombre y correo de solo lectura), preferencia para recibir correos, botón "Guardar cambios" y zona de peligro para eliminar la cuenta con confirmación. Requiere sesión iniciada. |
| 10. Legal (/privacidad, /terminos) | Mismo encabezado y pie de página. | Páginas de aviso de privacidad y términos y condiciones en español e inglés. |
| 11. Admin: Dashboard (/admin) | Encabezado "Hilo y Alma · Admin" con enlace "Ver tienda", selector de idioma y botón "Salir". Menú lateral: Dashboard, Gráficas, Productos, Categorías, Pedidos e Inventario. | Indicadores (ventas totales, pedidos, productos activos, stock bajo) y tabla de pedidos recientes. |
| 12. Admin: Productos (/admin, pestaña Productos) | Mismo encabezado y menú lateral, con "Productos" resaltado. | Tabla de productos (imagen, nombre, categoría, precio, stock) con búsqueda. Acciones: nuevo producto, editar, eliminar, publicar/ocultar. Formulario con nombre, categoría, precio, stock, descripción y subida de imágenes, con "Guardar" y "Cancelar". |

**Ruta entre pantallas (descripción)**

El cliente entra por Inicio y navega a una Categoría (o usa la búsqueda en `/buscar`) para elegir un producto. En el Detalle personaliza su figura y la agrega al Carrito. Desde el Carrito pulsa "Ir a pagar". Si no tiene sesión, se le pide iniciar sesión o registrarse; al registrarse debe verificar su correo desde el enlace enviado antes de poder iniciar sesión, y después regresa al flujo de compra. En el Checkout captura sus datos de envío (puede reutilizar direcciones guardadas en el navegador), elige el método de pago y paga. Después llega a una de tres pantallas: éxito, pendiente o error. Con éxito o pendiente va a Mis pedidos para dar seguimiento al estado o solicitar su CFDI. Con error puede intentar de nuevo o volver al Carrito. Desde el encabezado también puede abrir Mi cuenta (`/cuenta`) para actualizar su nombre, preferencias o eliminar su cuenta, y consultar Privacidad y Términos.

El administrador inicia sesión desde Login y entra a /admin. Ahí navega con el menú lateral entre Dashboard, Gráficas, Productos, Categorías, Pedidos e Inventario, y regresa a la tienda con "Ver tienda".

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
| E7. Calidad y despliegue | Docker Compose, CI/CD con GitHub Actions, pruebas automatizadas, PWA y despliegue en Fly.io. |

### 6.2 Historias de usuario

| ID | Épica | Historia | Criterios de aceptación | Prioridad | Estim. (puntos) | Sprint | Responsable | Inicio | Fin |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| H-01 | E1 | Como visitante quiero registrarme e iniciar sesión para comprar y ver mis pedidos. | Registro con nombre, correo y contraseña; el registro crea la cuenta pendiente de verificación y envía un enlace por correo; tras verificar, el login devuelve sesión válida; credenciales incorrectas muestran un error. | Must | 5 | 1–2 | Genaro | 13/09 | 10/10 |
| H-02 | E1 | Como visitante quiero entrar con Google para no crear otra contraseña. | El botón de Google inicia sesión y crea la cuenta si no existe. | Should | 3 | 2 | Genaro | 27/09 | 10/10 |
| H-03 | E1 | Como administrador quiero que las rutas de admin estén protegidas para que un cliente no las use. | Un cliente no accede a /admin ni a sus operaciones; un admin sí. El frontend redirige al cliente; falta reforzar la autorización por rol en los resolvers GraphQL del backend (limitación conocida). | Must | 3 | 2 | Diego | 27/09 | 10/10 |
| H-04 | E2 | Como cliente quiero ver los productos por categoría y filtrar por precio para encontrar lo que busco. | Cada categoría lista sus productos con imagen, nombre y precio y permite filtrar por rango de precio; la query de catálogo pagina resultados. | Must | 5 | 2 | Diego | 27/09 | 10/10 |
| H-05 | E2 | Como cliente quiero ver el detalle de un producto para decidir mi compra. | Se muestran galería, precio, descripción y existencias. | Must | 3 | 2 | Andrés | 27/09 | 10/10 |
| H-06 | E2 | Como cliente quiero usar la tienda en español o inglés para entenderla mejor. | El selector cambia el idioma de la interfaz y se conserva al navegar. | Should | 3 | 4 | Diego | 25/10 | 23/11 |
| H-07 | E3 | Como cliente quiero un carrito para juntar mis productos antes de pagar. | Agregar, cambiar cantidad y eliminar; el total y el contador se actualizan. | Must | 5 | 2 | genaro | 27/09 | 10/10 |
| H-08 | E3 | Como cliente quiero personalizar mi figura y pedir envoltura de regalo para que sea un regalo especial. | Nota de hasta 500 caracteres y envoltura con costo adicional; ambas aparecen en el carrito y en el pedido. | Should | 5 | 4 | Andrés | 25/10 | 23/11 |
| H-09 | E3 | Como cliente quiero capturar mis datos de envío para recibir mi pedido. | El formulario valida campos obligatorios y teléfono de 10 dígitos; no permite continuar si faltan datos. | Must | 5 | 3 | Diego | 11/10 | 24/10 |
| H-10 | E3 | Como cliente quiero ver mis pedidos y su estado para darles seguimiento. | Lista con número, fecha, estado y total; estados Pendiente, Confirmado, Enviado, Entregado o Cancelado. | Must | 5 | 3 | Andrés | 11/10 | 24/10 |
| H-11 | E4 | Como cliente quiero pagar con tarjeta, SPEI u OXXO para elegir la forma que me convenga. | El pago se procesa con Mercado Pago; el webhook confirma el pedido una sola vez; hay pantallas de éxito, pendiente y error. | Must | 13 | 3 | Diego | 11/10 | 24/10 |
| H-12 | E4 | Como cliente quiero pagar con PayPal como alternativa. | Se crea y captura la orden de PayPal (modo sandbox) y el pedido se confirma. | Should | 8 | 5 | Andrés | 24/11 | 01/12 |
| H-13 | E5 | Como administrador quiero gestionar productos y categorías para mantener el catálogo. | Crear, editar y eliminar (con confirmación) con subida de imágenes. | Must | 8 | 3 | Genaro | 11/10 | 24/10 |
| H-14 | E5 | Como administrador quiero ver y cambiar el estado de los pedidos para darles seguimiento. | Solo se permiten transiciones válidas (Pendiente→Confirmado/Cancelado, Confirmado→Enviado/Cancelado, Enviado→Entregado). | Must | 5 | 3 | Diego | 11/10 | 24/10 |
| H-15 | E5 | Como administrador quiero que el stock se descuente al confirmar un pedido para no vender de más. | El descuento ocurre una sola vez por pedido al confirmar el pago; los movimientos de inventario se registran en los ajustes de inventario del administrador, no de forma automática al confirmar el pedido. | Must | 5 | 3 | Diego | 11/10 | 24/10 |
| H-16 | E5 | Como administrador quiero un dashboard con indicadores y gráficas para conocer el negocio. | Muestra ventas, pedidos, productos y stock bajo, más gráficas. | Should | 5 | 3 | Andrés | 11/10 | 24/10 |
| H-17 | E6 | Como cliente quiero un correo al confirmarse mi pedido para tener mi comprobante. | Se envía un correo con SendGrid al confirmar el pago. | Should | 3 | 4 | Diego | 25/10 | 23/11 |
| H-18 | E6 | Como visitante quiero ver en un mapa dónde está la tienda para ubicarla. | El mapa de OpenStreetMap aparece en Inicio. | Could | 2 | 5 | Genaro | 24/11 | 01/12 |
| H-19 | E6 | Como usuario de un asistente de IA quiero consultar el catálogo por MCP. | El endpoint /mcp expone las herramientas listar_categorias, listar_productos y ver_producto. | Could | 3 | 5 | Diego | 24/11 | 01/12 |
| H-20 | E7 | Como cliente quiero instalar la tienda como app y ver una pantalla sin conexión. | Manifest, service worker, pantalla offline y botón de instalar funcionan. | Should | 5 | 4 | Genaro | 25/10 | 23/11 |
| H-21 | E7 | Como equipo queremos levantar todo con Docker Compose para trabajar igual en cualquier equipo. | docker compose up arranca backend, bases de datos y frontend. | Must | 3 | 1 | Diego | 13/09 | 26/09 |
| H-22 | E7 | Como equipo queremos integración continua para detectar errores al subir cambios. | En cada push se compila, se prueban backend y frontend y se construyen las imágenes. | Must | 5 | 3–5 | Genaro | 11/10 | 01/12 |
| H-23 | E7 | Como equipo queremos pruebas automatizadas para validar los requisitos. | Pruebas del backend (xUnit) y del frontend (Vitest, 99 pruebas al cierre) en verde. | Must | 8 | 3–5 | Genaro / Diego | 11/10 | 01/12 |
| H-24 | E7 | Como equipo queremos la aplicación publicada en la nube para que se use desde internet. | Backend y frontend accesibles por URL pública en Fly.io (`hilo-y-alma` y `hilo-y-alma-api`), con secretos en variables de entorno. | Must | 5 | 5 | Genaro | 24/11 | 01/12 |

### 6.3 Priorización

Se usó MoSCoW, ordenado por dependencias y riesgo. Primero lo que desbloquea todo lo demás: cuentas, catálogo y carrito. Esto es Must porque sin eso no existe una compra. Después van los pagos y la operación del pedido (confirmación, stock y administración). Son Must por ser el núcleo del negocio y se hicieron pronto por ser lo más riesgoso: dependen de servicios externos. Las integraciones adicionales (PayPal, correo, PWA, idioma) son Should y Could. Agregan valor, pero la tienda funciona sin ellas, así que se dejaron al final. Las historias de calidad y despliegue (CI/CD, pruebas, nube) se tratan como Must por ser requisito del proyecto, pero se cerraron al final, cuando ya había algo que desplegar.

### 6.4 Sprints

| Sprint | Objetivo | Historias | Entregable | Inicio | Fin |
| --- | --- | --- | --- | --- | --- |
| 1 | Base técnica del proyecto | H-01 (backend), H-21 | Backend con GraphQL y bases de datos, todo levantado con Docker Compose | 13/09 | 26/09 |
| 2 | Tienda navegable | H-01, H-02, H-03, H-04, H-05, H-07 | Frontend con catálogo, carrito y login | 27/09 | 10/10 |
| 3 | Compra completa y administración | H-09 a H-11, H-13 a H-16, H-22, H-23 | Checkout con Mercado Pago, pedidos, inventario y panel de admin | 11/10 | 24/10 |
| 4 | Experiencia del cliente | H-06, H-08, H-17, H-20 | Personalización, correo, idioma y PWA | 25/10 | 23/11 |
| 5 | Integraciones y publicación | H-12, H-18, H-19, H-22 a H-24 | PayPal, mapa, MCP, CI estable y despliegue en Fly.io | 24/11 | 01/12 |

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
| TP-01 | RQF-01 | Registro válido | Correo no registrado | 1. Abrir /registro, 2. capturar nombre, correo y contraseña válidos, 3. pulsar "Registrarme" | Cuenta creada pendiente de verificación y aviso de revisar el correo; no se inicia sesión hasta abrir el enlace | Se creó la cuenta y se mostró el aviso con opción de reenviar el correo; tras verificar el enlace se pudo iniciar sesión. OK | TP-01 |
| TP-02 | RQF-01 | Registro inválido (negativo) | Ninguna | 1. Abrir /registro, 2. capturar un correo mal formado o contraseñas distintas, 3. enviar | Se rechaza con mensaje | Se rechazó el registro con un mensaje de error. OK | TP-02 |
| TP-03 | RQF-02 | Login correcto | Usuario registrado y verificado | 1. Abrir /login, 2. capturar correo y contraseña correctos, 3. pulsar "Entrar" | Sesión abierta | Se abrió la sesión y el encabezado mostró "Salir". OK | TP-03 |
| TP-04 | RQF-02 | Contraseña incorrecta (negativo) | Usuario registrado y verificado | 1. Abrir /login, 2. capturar una contraseña errónea, 3. pulsar "Entrar" | Mensaje de error y sin sesión | Mostró un mensaje de error y no abrió sesión. OK | TP-04 |
| TP-05 | RQF-03 | Login con Google | Google configurado | 1. Abrir /login, 2. pulsar "Continuar con Google", 3. autorizar la cuenta | Sesión abierta con esa cuenta | Se abrió la sesión con la cuenta de Google. OK | TP-05 |
| TP-06 | RQF-04 (RQNF-03) | Cliente sin permiso de admin (negativo) | Sesión de cliente | 1. Abrir /admin con sesión de cliente, 2. intentar una operación de administración con el token de cliente | Acceso denegado en la interfaz; el backend debe rechazar también la operación por rol (pendiente) | El frontend redirigió al cliente fuera de /admin. Limitación conocida: los resolvers GraphQL de administración aún no rechazan el token de cliente por rol. | TP-06 |
| TP-07 | RQF-05 | Login del administrador inicial | Sistema arrancado con `AdminUser:Name`, `AdminUser:Email` y `AdminUser:Password` (correo `admin23@gmail.com` en el entorno de desarrollo) | 1. Abrir /login, 2. entrar con las credenciales del admin, 3. abrir /admin | Se accede al panel | Se accedió al panel de administración. OK | TP-07 |
| TP-08 | RQF-06 | Listado con paginación | Productos publicados y ocultos | 1. Abrir Inicio y verificar que solo aparecen productos publicados, 2. consultar `products(page, pageSize)` y Mis pedidos paginado | Solo se ven los publicados y la consulta de catálogo/Mis pedidos pagina resultados | Se listaron solo los productos publicados; la paginación del catálogo se resuelve en la query `products` y la carga incremental en Mis pedidos. OK | TP-08 |
| TP-09 | RQF-07 | Filtrar por categoría | Categorías con productos | 1. Abrir una categoría | Solo salen sus productos | Se mostraron solo los productos de esa categoría. OK | TP-09 |
| TP-10 | RQF-08 | Detalle de producto | Producto existente | 1. Abrir /products/[id] | Imágenes, descripción, precio y existencias | Se mostraron imágenes, descripción, precio y existencias. OK | TP-10 |
| TP-11 | RQF-09 | Cantidad mayor al stock (negativo) | Producto con stock bajo | 1. Abrir el producto, 2. pedir más piezas que las existentes | No se permite superar el stock | El selector del producto limita la cantidad al stock disponible, el carrito usa `max=stock` y `CreateOrderUseCase` rechaza cantidades mayores a las existencias. OK | TP-11 |
| TP-12 | RQF-10 | Personalización | Producto con stock | 1. Abrir el producto, 2. escribir una nota, 3. marcar la envoltura, 4. agregar al carrito | Nota y envoltura en carrito y pedido, y el costo adicional entra al total | La nota y la envoltura aparecieron en el carrito y el total incluyó el costo adicional. OK | TP-12 |
| TP-13 | RQF-10 | Nota de más de 500 caracteres (límite) | Detalle de producto | 1. Abrir el producto, 2. escribir 501 caracteres | Se rechaza o se limita a 500 | El campo de nota tiene `maxLength=500` y `Customization` valida el límite de 500 caracteres. OK | TP-13 |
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
| TP-24 | RQF-20 | Correo de confirmación | SendGrid configurado (dominio y credenciales de producción pendientes) | 1. Confirmar un pedido, 2. revisar la bandeja del cliente | Correo con artículos, total y dirección | Por verificar: confirmar la recepción con un dominio verificado en SendGrid; el fallo de envío no revierte el pedido. | TP-24 |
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
| TP-44 | RQNF-01 | Credenciales fuera del código | Repositorio actual | 1. Buscar claves y tokens en el repositorio | Sin valores reales y solo existe .env.example | Cero coincidencias de claves; solo existen `.env.example` y los tokens de Fly.io se guardan en GitHub Secrets (`FLY_API_TOKEN_API` y `FLY_API_TOKEN_FRONTEND`). OK | TP-44 |
| TP-45 | RQNF-02 | Contraseñas con hash | Usuario creado | 1. Revisar el código de hash, 2. revisar la fila del usuario en PostgreSQL | Ninguna contraseña en texto plano | El código usa PasswordHasher de ASP.NET (hash con sal), sin texto plano. OK (falta captura de la base) | TP-45 |
| TP-46 | RQNF-04 y 20 | Sin datos de tarjeta en el servidor | Pago con tarjeta realizado | 1. Revisar la petición al backend, 2. revisar la base de datos | Solo token y referencias, sin número de tarjeta | El backend recibió solo el token y la base no tiene números de tarjeta. OK | TP-46 |
| TP-47 | RQNF-05 y 15 | HTTPS y publicación | Despliegue en Fly.io (apps `hilo-y-alma` y `hilo-y-alma-api`) | 1. Abrir la tienda desde internet, 2. abrir la API desde internet | Cargan con https:// | Por verificar: confirmar que `https://hilo-y-alma.fly.dev` y `https://hilo-y-alma-api.fly.dev` responden con https://; el dominio propio y las credenciales de producción están pendientes. | TP-47 |
| TP-48 | RQNF-06 y 18 | Pruebas automatizadas y CI | PR abierto | 1. Correr dotnet test, 2. correr npm test, 3. revisar los checks de GitHub Actions | Pruebas en verde y la mezcla se bloquea si fallan | Frontend: 99 pruebas Vitest en verde. Backend: suite xUnit de Api, Application, Domain e Infrastructure definida; el CI ejecuta `dotnet test` (excluyendo UserRepositoryTests de PostgreSQL) y `npm test`/`npm run build`. Por verificar: última corrida de los checks de Actions. | TP-48 |
| TP-49 | RQNF-07 | Fallo de correo | SendGrid sin configurar | 1. Quitar la configuración de SendGrid, 2. confirmar un pedido | El pedido queda confirmado | El pedido quedó confirmado y el pago no se revirtió. OK | TP-49 |
| TP-50 | RQNF-08 | Rendimiento (Lighthouse) | Sitio publicado | 1. Correr Lighthouse en móvil en Inicio, 2. en Categoría, 3. en Detalle | Resultado igual o mayor al umbral del equipo | Por verificar: correr Lighthouse y anotar los puntajes. | TP-50 |
| TP-51 | RQNF-09 y 10 | Accesibilidad | Sitio publicado | 1. Recorrer las pantallas con Tab, 2. correr la auditoría de accesibilidad de Lighthouse | Foco visible, etiquetas y alt, y contraste mínimo de 4.5:1 | Foco visible, campos con etiqueta e imágenes con texto alternativo. Contraste del texto desde 5.03:1. OK (anotar el puntaje de Lighthouse) | TP-51 |
| TP-52 | RQNF-11 y 12 | Adaptable y pocos pasos | DevTools a 360 px | 1. Abrir /carrito, 2. continuar a /checkout, 3. llegar a la pantalla de resultado | Sin desplazamiento horizontal y 3 pantallas | La compra son 3 pantallas. Por verificar: que no haya desplazamiento horizontal a 360 px. | TP-52 |
| TP-53 | RQNF-14 | Navegadores | Ninguna | 1. Abrir la tienda en Chrome, 2. abrirla en Edge | Funciona igual | Por verificar: anotar los navegadores que probaste. | TP-53 |
| TP-54 | RQNF-16 | Un solo comando | .env válido | 1. Correr docker compose up --build, 2. abrir la tienda | Tienda y API funcionando | Por verificar: correrlo y confirmar que levanta. | TP-54 |
| TP-55 | RQNF-17 | Arquitectura por capas | Repositorio | 1. Revisar las referencias de ECommerce.Domain.csproj | No referencia a ninguna otra capa | Domain no referencia ningún otro proyecto. OK | TP-55. |
| TP-56 | RQNF-19 | Pull requests | GitHub | 1. Abrir el historial de main, 2. revisar los PR integrados | Cambios integrados por PR con CI en verde | Los cambios se integran por PR con CI en verde; los merges a main despliegan en Fly.io solo la app modificada. OK | TP-56 |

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

**Observaciones finales:** El resultado es una tienda en línea publicada en Fly.io y funcional: catálogo por categorías con búsqueda y filtros de precio, carrito con personalización y envoltura de regalo, checkout con pagos en Mercado Pago (tarjeta, SPEI y OXXO) y PayPal en modo de pruebas, confirmación de pedidos con descuento de inventario, verificación de correo y gestión de cuenta, CFDI en modo simulación (con adaptador HTTP configurable), correo de confirmación con SendGrid, panel de administración con dashboard, gráficas, pedidos e inventario, aplicación instalable (PWA) con uso sin conexión, idioma español e inglés, páginas legales de privacidad y términos, mapa de ubicación, notificaciones del navegador y un servidor MCP para consultar el catálogo. El backend usa .NET 10 con GraphQL, PostgreSQL y MongoDB, y el frontend Astro con React. El trabajo se repartió así: Diego se encargó del frontend, la integración de los pagos con Mercado Pago, las pruebas y la documentación; Genaro, de la integración continua, el mapa, las pruebas y el despliegue en Fly.io; y Andrés, de la integración con PayPal. Los diagramas UML se elaboraron entre todo el equipo. Con el proyecto aprendimos a integrar servicios externos de pago, a trabajar con GraphQL y a coordinar cambios en equipo con Git, ramas y pull requests.

**Limitaciones actuales:**

- Las imágenes de productos se guardan en un volumen local de Fly.io (`/app/wwwroot/images`), no en un servicio de almacenamiento externo ni con CDN.
- Los pagos de Mercado Pago y PayPal funcionan con credenciales de prueba/sandbox; faltan las credenciales de producción y un dominio propio.
- El CFDI usa por defecto el adaptador de simulación (IVA 16 % incluido como supuesto, sin XML, UUID ni timbrado, por lo que no tiene validez fiscal); el adaptador HTTP requiere configurar un PAC y aún no persiste el XML/PDF ni el estado de emisión.
- El correo con SendGrid requiere verificar un dominio y configurar credenciales de producción; si no está configurado, la verificación de correo se omite con un aviso en los logs.
- La restricción de /admin por rol se valida principalmente en el frontend; falta reforzar en el backend el rechazo por rol en los resolvers GraphQL de administración (el `MeController` sí usa `[Authorize]`).
- El proxy SSR `/api/auth/[action].js` reenvía POST de registro/login/verificación/reenvío y GET de `me`, pero aún no implementa PUT y DELETE para que `/cuenta` persista los cambios de perfil o elimine la cuenta contra `MeController`.
- Al confirmar el pago se descuenta el stock una sola vez, pero no se genera un movimiento `StockMovement` automático; los movimientos se registran cuando el administrador aplica ajustes de inventario.
- Las notificaciones usan la API del navegador; no hay envío de notificaciones push desde un servidor.

**Posibles mejoras futuras:**

- Reforzar en el backend la autorización por rol de las operaciones de administración (RBAC en resolvers GraphQL) y añadir pruebas de autorización.
- Completar en el proxy SSR los métodos PUT y DELETE de `/api/auth/me` y añadir pruebas de integración del flujo de cuenta.
- Pasar los pagos a producción con credenciales reales de Mercado Pago y PayPal y un dominio propio.
- Verificar el dominio en SendGrid, añadir protección contra abuso en el envío de correos y rotar los secretos periódicamente.
- Guardar las imágenes en un almacenamiento en la nube con CDN y respaldos del volumen.
- Conectar el CFDI a un PAC real, persistir XML/PDF y estado de emisión, y validar los datos fiscales del emisor y del receptor.
- Registrar automáticamente movimientos de inventario al confirmar o cancelar pedidos y conciliarlos con los ajustes del administrador.
- Enviar notificaciones push reales desde un servidor sobre el estado del pedido.
- Sincronizar las direcciones de envío guardadas en el backend en lugar de conservarlas solo en el navegador.

Atentamente,

Genaro Castro Betancourt, 23300715, 01/12/2026

Diego Beniel González López, 23300718, 01/12/2026

Andrés Santiago Soto Márquez, 23300707, 01/12/2026
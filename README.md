# \#  Sistema de Gestión de Pagos por Equipos

# 

# \##  Proyecto de Portfolio

# 

# Este proyecto forma parte de mi portfolio como desarrollador, enfocado en el desarrollo de aplicaciones empresariales utilizando Arquitectura Limpia (Clean Architecture) y principios de Domain Driven Design (DDD).

# 

# \---

# 

# \##  Descripción

# 

# Sistema web desarrollado para gestionar los pagos realizados por distintos equipos de trabajo dentro de una empresa.  

# Permite registrar gastos, administrar usuarios y generar reportes, aplicando control de acceso basado en roles.

# 

# \---

# 

# \##  Objetivo

# 

# Construir una solución escalable y mantenible que contemple separación de responsabilidades, reglas de negocio claras y acceso a datos eficiente.

# 

# \---

# 

# \##  Tecnologías utilizadas

# 

# \- C#

# \- .NET 8

# \- ASP.NET MVC

# \- ASP.NET Web API

# \- Entity Framework Core 8

# \- LINQ

# 

# \---

# 

# \##  Arquitectura

# 

# El sistema fue desarrollado siguiendo principios de:

# 

# \- \*\*Clean Architecture\*\*

# \- \*\*Domain Driven Design (DDD)\*\*

# 

# Capas principales:

# 

# \- \*\*Dominio\*\*: entidades y reglas de negocio  

# \- \*\*Aplicación\*\*: casos de uso  

# \- \*\*Infraestructura\*\*: acceso a datos (Entity Framework)  

# \- \*\*Presentación\*\*: MVC + Web API  

# 

# \---

# 

# \##  Roles del sistema

# 

# \- \*\*Administrador\*\*

# \- \*\*Gerente\*\*

# \- \*\*Usuario\*\*

# 

# Cada rol posee distintos niveles de acceso a funcionalidades.

# 

# \---

# 

# \##  Funcionalidades principales

# 

# \###  RF1 – Login de usuarios

# \- Autenticación de usuarios en la aplicación MVC

# 

# \###  RF2 – Gestión de tipos de gasto (Administrador)

# \- Alta, baja y modificación de tipos de gasto

# 

# \###  RF3 – Registro de pagos

# \- Carga de pagos por parte de usuarios  

# \- Asociación a equipos de trabajo  

# 

# \###  RF4 – Listado mensual de pagos (Gerente)

# \- Visualización de pagos por período

# 

# \###  RF5 – Alta de usuarios (Administrador / Gerente)

# \- Creación y gestión de usuarios

# 

# \###  RF6 – Reporte de usuarios con altos gastos (Gerente)

# \- Filtrado de usuarios que superan un monto total dado

# 

# \###  RF7 – API de consulta de pagos

# \- Endpoint Web API sin autenticación para obtener datos de pagos

# 

# \---

# 

# \##  Persistencia de datos

# 

# \- Implementada con \*\*Entity Framework Core 8\*\*

# \- Uso de \*\*LINQ (sintaxis de métodos)\*\* para consultas

# 

# \---

# 

# \##  Ejecución

# 

# 1\. Clonar el repositorio  

# 2\. Configurar la base de datos  

# 3\. Ejecutar la solución en Visual Studio  

# 4\. Iniciar proyecto MVC y Web API  

# 

# \---

# 

# \##  Acceso al sistema (usuarios de prueba)

# 

# Para facilitar la evaluación del sistema, se incluyen los siguientes usuarios de prueba:

# 

# | Email                    | Contraseña |

# |--------------------------|------------|

# | libsor@empresa.com       | 067811cc   |

# | marrod@empresa.com       | 6d6cb40c   |

# | carsos@empresa.com       | 7e23a869   |

# | anagom@empresa.com       | 21212121   |

# | luimar@empresa.com       | 6a95793d   |

# | sopere@empresa.com       | 22334455   |

# | matlop@empresa.com       | 33445566   |

# | romaco@empresa.com       | 44556677   |

# | joafer@empresa.com       | 55667788   |

# | eleben@empresa.com       | 66778899   |

# | chrcab@laempresa.com     | a89ea441   |

# | fernun@laempresa.com     | 123123123  |

# | fernun1702@laempresa.com | 23fc0423   |

# 

# >  Estos usuarios son únicamente para pruebas y están precargados en el sistema.

# 

# \---

# 

# \##  Autor

# 

# \- Christian Cabaleiro


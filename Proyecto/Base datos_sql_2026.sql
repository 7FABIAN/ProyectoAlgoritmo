-- Crear la base de datos (si no existe)
CREATE DATABASE IF NOT EXISTS plataforma_educativa;
USE plataforma_educativa;

-- Eliminar tablas existentes (para empezar limpio)
DROP TABLE IF EXISTS opciones;
DROP TABLE IF EXISTS preguntas;
DROP TABLE IF EXISTS modulos;
DROP TABLE IF EXISTS usuarios;

-- Tabla de usuarios
CREATE TABLE usuarios (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    clave VARCHAR(100) NOT NULL,
    rol ENUM('Jugador', 'Administrador') NOT NULL,
    puntos INT DEFAULT 0
);

-- Tabla de módulos
CREATE TABLE modulos (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nombre_es VARCHAR(200) NOT NULL,
    nombre_en VARCHAR(200) NOT NULL
);

-- Tabla de preguntas
CREATE TABLE preguntas (
    id INT AUTO_INCREMENT PRIMARY KEY,
    modulo_id INT NOT NULL,
    texto_es TEXT NOT NULL,
    texto_en TEXT NOT NULL,
    imagen_url VARCHAR(500) DEFAULT NULL,
    FOREIGN KEY (modulo_id) REFERENCES modulos(id) ON DELETE CASCADE
);

-- Tabla de opciones
CREATE TABLE opciones (
    id INT AUTO_INCREMENT PRIMARY KEY,
    pregunta_id INT NOT NULL,
    texto_es TEXT NOT NULL,
    texto_en TEXT NOT NULL,
    es_correcta BOOLEAN NOT NULL,
    FOREIGN KEY (pregunta_id) REFERENCES preguntas(id) ON DELETE CASCADE
);

-- =============================================
-- DATOS INICIALES: 4 módulos con 3 preguntas c/u
-- Opciones correctas variadas (no siempre la primera)
-- =============================================

-- Usuario administrador (clave: admin123)
INSERT INTO usuarios (nombre, clave, rol, puntos) VALUES 
('admin', 'admin123', 'Administrador', 0);

-- Usuario jugador de ejemplo (clave: jugador)
INSERT INTO usuarios (nombre, clave, rol, puntos) VALUES 
('jugador1', 'jugador', 'Jugador', 0);

-- --------------------------------------------------
-- MÓDULO 1: Cálculo
-- --------------------------------------------------
INSERT INTO modulos (nombre_es, nombre_en) VALUES 
('Cálculo', 'Calculus');
SET @mod_calculo = LAST_INSERT_ID();

-- Pregunta 1 (correcta en posición 1)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_calculo, '¿Cuál es la derivada de f(x) = x²?', 'What is the derivative of f(x) = x²?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, '2x', '2x', TRUE),
(@p, 'x', 'x', FALSE),
(@p, 'x²', 'x²', FALSE),
(@p, '1', '1', FALSE);

-- Pregunta 2 (correcta en posición 3)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_calculo, '¿Qué representa la integral definida de una función?', 'What does the definite integral of a function represent?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'La pendiente de la tangente', 'The slope of the tangent', FALSE),
(@p, 'El valor máximo de la función', 'The maximum value of the function', FALSE),
(@p, 'El área bajo la curva', 'The area under the curve', TRUE),
(@p, 'La derivada en un punto', 'The derivative at a point', FALSE);

-- Pregunta 3 (correcta en posición 2)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_calculo, 'Límite cuando x → 0 de sen(x)/x es:', 'Limit as x → 0 of sin(x)/x is:');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, '0', '0', FALSE),
(@p, '1', '1', TRUE),
(@p, '∞', '∞', FALSE),
(@p, 'No existe', 'Does not exist', FALSE);

-- --------------------------------------------------
-- MÓDULO 2: Arquitectura del computador
-- --------------------------------------------------
INSERT INTO modulos (nombre_es, nombre_en) VALUES 
('Arquitectura del computador', 'Computer Architecture');
SET @mod_arqui = LAST_INSERT_ID();

-- Pregunta 1 (correcta en posición 4)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_arqui, '¿Qué significa CPU?', 'What does CPU stand for?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Unidad de Control Principal', 'Main Control Unit', FALSE),
(@p, 'Unidad de Procesamiento Rápido', 'Fast Processing Unit', FALSE),
(@p, 'Unidad de Cálculo y Proceso', 'Calculation and Process Unit', FALSE),
(@p, 'Unidad Central de Procesamiento', 'Central Processing Unit', TRUE);

-- Pregunta 2 (correcta en posición 1)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_arqui, '¿Cuál es la función principal de la memoria RAM?', 'What is the main function of RAM?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Almacenar datos temporalmente mientras el equipo está encendido', 'Store data temporarily while the computer is on', TRUE),
(@p, 'Guardar datos de forma permanente', 'Store data permanently', FALSE),
(@p, 'Ejecutar instrucciones del procesador', 'Execute processor instructions', FALSE),
(@p, 'Controlar los periféricos de entrada/salida', 'Control input/output peripherals', FALSE);

-- Pregunta 3 (correcta en posición 2)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_arqui, '¿Qué componente se encarga de los cálculos aritméticos y lógicos?', 'Which component handles arithmetic and logic operations?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Unidad de Control', 'Control Unit', FALSE),
(@p, 'ALU (Unidad Aritmético-Lógica)', 'ALU (Arithmetic Logic Unit)', TRUE),
(@p, 'Registros', 'Registers', FALSE),
(@p, 'Caché', 'Cache', FALSE);

-- --------------------------------------------------
-- MÓDULO 3: Antropología
-- --------------------------------------------------
INSERT INTO modulos (nombre_es, nombre_en) VALUES 
('Antropología', 'Anthropology');
SET @mod_antro = LAST_INSERT_ID();

-- Pregunta 1 (correcta en posición 3)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_antro, '¿Qué estudia la antropología?', 'What does anthropology study?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Solo las sociedades antiguas', 'Only ancient societies', FALSE),
(@p, 'La evolución de las especies animales', 'The evolution of animal species', FALSE),
(@p, 'El ser humano en todas sus dimensiones (cultural, social, biológica)', 'The human being in all its dimensions (cultural, social, biological)', TRUE),
(@p, 'Los fenómenos naturales', 'Natural phenomena', FALSE);

-- Pregunta 2 (correcta en posición 1)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_antro, '¿Quién es considerado el padre de la antropología moderna?', 'Who is considered the father of modern anthropology?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Franz Boas', 'Franz Boas', TRUE),
(@p, 'Charles Darwin', 'Charles Darwin', FALSE),
(@p, 'Bronisław Malinowski', 'Bronisław Malinowski', FALSE),
(@p, 'Claude Lévi-Strauss', 'Claude Lévi-Strauss', FALSE);

-- Pregunta 3 (correcta en posición 4)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_antro, '¿Qué método de investigación es característico de la antropología?', 'Which research method is characteristic of anthropology?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Experimentación en laboratorio', 'Laboratory experimentation', FALSE),
(@p, 'Encuestas masivas', 'Mass surveys', FALSE),
(@p, 'Análisis de datos cuantitativos', 'Quantitative data analysis', FALSE),
(@p, 'Trabajo de campo y observación participante', 'Fieldwork and participant observation', TRUE);

-- --------------------------------------------------
-- MÓDULO 4: Deportes
-- --------------------------------------------------
INSERT INTO modulos (nombre_es, nombre_en) VALUES 
('Deportes', 'Sports');
SET @mod_deportes = LAST_INSERT_ID();

-- Pregunta 1 (correcta en posición 2)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_deportes, '¿En qué deporte se utiliza un "touchdown"?', 'In which sport is a "touchdown" used?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Fútbol soccer', 'Soccer', FALSE),
(@p, 'Fútbol americano', 'American football', TRUE),
(@p, 'Baloncesto', 'Basketball', FALSE),
(@p, 'Rugby', 'Rugby', FALSE);

-- Pregunta 2 (correcta en posición 1)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_deportes, '¿Cuántos jugadores componen un equipo de baloncesto en la cancha?', 'How many players make up a basketball team on the court?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, '5', '5', TRUE),
(@p, '6', '6', FALSE),
(@p, '7', '7', FALSE),
(@p, '4', '4', FALSE);

-- Pregunta 3 (correcta en posición 3)
INSERT INTO preguntas (modulo_id, texto_es, texto_en) VALUES 
(@mod_deportes, '¿Qué país ha ganado más Copas Mundiales de fútbol masculino?', 'Which country has won the most FIFA World Cups in men\'s football?');
SET @p = LAST_INSERT_ID();
INSERT INTO opciones (pregunta_id, texto_es, texto_en, es_correcta) VALUES 
(@p, 'Alemania', 'Germany', FALSE),
(@p, 'Italia', 'Italy', FALSE),
(@p, 'Brasil', 'Brazil', TRUE),
(@p, 'Argentina', 'Argentina', FALSE);

-- Fin del script
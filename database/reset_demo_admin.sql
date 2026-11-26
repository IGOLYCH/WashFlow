-- Восстановление демо-учётки WashFlow после импорта схемы.
-- Выполнить в той же базе, на которую указывает washflow.config.
USE washflow;

INSERT INTO users (role_id, full_name, email, password_hash, active)
VALUES (1, 'Администратор Системы', 'admin@washflow.ru',
        '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1)
ON DUPLICATE KEY UPDATE
    password_hash = '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq',
    active = 1;

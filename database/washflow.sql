-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Хост: 127.0.0.1:3306
-- Время создания: Ноя 25 2026 г., 15:15
-- Версия сервера: 8.0.30
-- Версия PHP: 7.2.34

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `washflow`
--

DELIMITER $$
--
-- Функции
--
CREATE DEFINER=`root`@`%` FUNCTION `fn_bonus_calc` (`p_bonus_type_id` INT UNSIGNED, `p_location_id` INT UNSIGNED, `p_from` DATE, `p_to` DATE) RETURNS DECIMAL(10,2) READS SQL DATA BEGIN
  DECLARE v_method VARCHAR(10);
  DECLARE v_rate   DECIMAL(10,2);
  DECLARE v_res    DECIMAL(10,2);
  SELECT calc_method, rate INTO v_method, v_rate
  FROM bonus_types
  WHERE bonus_type_id = p_bonus_type_id;
  IF v_method = 'percent' THEN
    SET v_res = fn_location_revenue(p_location_id, p_from, p_to) * v_rate / 100;
  ELSE
    SET v_res = v_rate;
  END IF;
  RETURN ROUND(v_res, 2);
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_location_bonuses` (`p_location_id` INT UNSIGNED, `p_from` DATE, `p_to` DATE) RETURNS DECIMAL(12,2) READS SQL DATA BEGIN
  DECLARE v_sum DECIMAL(12,2);
  SELECT COALESCE(SUM(amount), 0) INTO v_sum
  FROM bonuses
  WHERE location_id = p_location_id
    AND status IN ('approved','paid')
    AND period_start BETWEEN p_from AND p_to;
  RETURN v_sum;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_location_materials_cost` (`p_location_id` INT UNSIGNED, `p_from` DATE, `p_to` DATE) RETURNS DECIMAL(12,2) READS SQL DATA BEGIN
  DECLARE v_sum DECIMAL(12,2);
  SELECT COALESCE(SUM(m.quantity * fn_material_avg_price(m.material_id)), 0) INTO v_sum
  FROM movements m
  WHERE m.location_id = p_location_id
    AND m.type = 'out'
    AND DATE(m.occurred_at) BETWEEN p_from AND p_to;
  RETURN v_sum;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_location_report` (`p_location_id` INT UNSIGNED, `p_from` DATE, `p_to` DATE) RETURNS JSON READS SQL DATA BEGIN
  DECLARE v_cnt   INT;
  DECLARE v_rev   DECIMAL(12,2);
  DECLARE v_cost  DECIMAL(12,2);
  DECLARE v_bonus DECIMAL(12,2);

  -- количество завершённых заказов
  SELECT COUNT(*) INTO v_cnt
  FROM orders
  WHERE location_id = p_location_id AND status = 'done'
    AND DATE(completed_at) BETWEEN p_from AND p_to;

  -- выручка = сумма позиций завершённых заказов
  SELECT COALESCE(SUM(oi.quantity * oi.unit_price), 0) INTO v_rev
  FROM orders o
  JOIN order_items oi ON oi.order_id = o.order_id
  WHERE o.location_id = p_location_id AND o.status = 'done'
    AND DATE(o.completed_at) BETWEEN p_from AND p_to;

  -- себестоимость расхода материалов (по средней цене закупок точки)
  SELECT COALESCE(SUM(m.quantity * COALESCE((
           SELECT SUM(pi.quantity * pi.unit_price) / NULLIF(SUM(pi.quantity), 0)
           FROM purchase_items pi
           JOIN purchases p ON p.purchase_id = pi.purchase_id
           WHERE pi.material_id = m.material_id
             AND p.location_id  = m.location_id
             AND p.status = 'received'), 0)), 0) INTO v_cost
  FROM movements m
  WHERE m.location_id = p_location_id AND m.type = 'out'
    AND DATE(m.occurred_at) BETWEEN p_from AND p_to;

  -- премии точки за период
  SELECT COALESCE(SUM(amount), 0) INTO v_bonus
  FROM bonuses
  WHERE location_id = p_location_id
    AND status IN ('approved', 'paid')
    AND period_start <= p_to AND period_end >= p_from;

  RETURN JSON_OBJECT(
    'location_id',    p_location_id,
    'period_start',   p_from,
    'period_end',     p_to,
    'orders_count',   v_cnt,
    'revenue',        v_rev,
    'materials_cost', v_cost,
    'bonuses_total',  v_bonus,
    'net_profit',     v_rev - v_cost - v_bonus
  );
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_location_revenue` (`p_location_id` INT UNSIGNED, `p_from` DATE, `p_to` DATE) RETURNS DECIMAL(12,2) READS SQL DATA BEGIN
  DECLARE v_sum DECIMAL(12,2);
  SELECT COALESCE(SUM(oi.quantity * oi.unit_price), 0) INTO v_sum
  FROM orders o
  JOIN order_items oi ON oi.order_id = o.order_id
  WHERE o.location_id = p_location_id
    AND o.status = 'done'
    AND DATE(o.completed_at) BETWEEN p_from AND p_to;
  RETURN v_sum;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_material_avg_price` (`p_material_id` INT UNSIGNED) RETURNS DECIMAL(10,2) READS SQL DATA BEGIN
  DECLARE v_price DECIMAL(10,2);
  SELECT COALESCE(SUM(quantity * unit_price) / NULLIF(SUM(quantity), 0), 0) INTO v_price
  FROM purchase_items
  WHERE material_id = p_material_id;
  RETURN v_price;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_order_duration_min` (`p_order_id` INT UNSIGNED) RETURNS INT READS SQL DATA BEGIN
  DECLARE v_min INT;
  SELECT TIMESTAMPDIFF(MINUTE, started_at, completed_at) INTO v_min
  FROM orders
  WHERE order_id = p_order_id;
  RETURN v_min;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_order_total` (`p_order_id` INT UNSIGNED) RETURNS DECIMAL(12,2) READS SQL DATA BEGIN
  DECLARE v_total DECIMAL(12,2);
  SELECT COALESCE(SUM(quantity * unit_price), 0) INTO v_total
  FROM order_items
  WHERE order_id = p_order_id;
  RETURN v_total;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_post_load_min` (`p_post_id` INT UNSIGNED, `p_from` DATE, `p_to` DATE) RETURNS INT READS SQL DATA BEGIN
  DECLARE v_min INT;
  SELECT COALESCE(SUM(TIMESTAMPDIFF(MINUTE, o.started_at, o.completed_at)), 0) INTO v_min
  FROM orders o JOIN shifts s ON s.shift_id = o.shift_id
  WHERE s.post_id = p_post_id
    AND o.status = 'done'
    AND DATE(o.completed_at) BETWEEN p_from AND p_to;
  RETURN v_min;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_queue_position` (`p_order_id` INT UNSIGNED) RETURNS INT READS SQL DATA BEGIN
  DECLARE v_id INT UNSIGNED;
  DECLARE v_loc INT UNSIGNED;
  DECLARE v_pos INT;
  SELECT queue_entry_id INTO v_id FROM queue WHERE order_id = p_order_id;
  IF v_id IS NULL THEN RETURN NULL; END IF;
  SELECT location_id INTO v_loc FROM orders WHERE order_id = p_order_id;
  SELECT COUNT(*) + 1 INTO v_pos
  FROM queue q JOIN orders o ON o.order_id = q.order_id
  WHERE o.location_id = v_loc
    AND q.status IN ('waiting','called','serving')
    AND q.queue_entry_id < v_id;
  RETURN v_pos;
END$$

CREATE DEFINER=`root`@`%` FUNCTION `fn_stock_balance` (`p_location_id` INT UNSIGNED, `p_material_id` INT UNSIGNED) RETURNS DECIMAL(10,3) READS SQL DATA BEGIN
  DECLARE v_bal DECIMAL(10,3);
  SELECT COALESCE(SUM(CASE type
                        WHEN 'in'  THEN  quantity
                        WHEN 'out' THEN -quantity
                        ELSE quantity END), 0) INTO v_bal
  FROM movements
  WHERE location_id = p_location_id
    AND material_id = p_material_id;
  RETURN v_bal;
END$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Структура таблицы `bonuses`
--

CREATE TABLE `bonuses` (
  `bonus_id` int UNSIGNED NOT NULL,
  `user_id` int UNSIGNED NOT NULL,
  `bonus_type_id` int UNSIGNED NOT NULL,
  `location_id` int UNSIGNED NOT NULL,
  `amount` decimal(10,2) NOT NULL DEFAULT '0.00',
  `status` enum('accrued','approved','paid','cancelled') NOT NULL DEFAULT 'accrued',
  `period_start` date NOT NULL,
  `period_end` date NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `bonuses`
--

INSERT INTO `bonuses` (`bonus_id`, `user_id`, `bonus_type_id`, `location_id`, `amount`, `status`, `period_start`, `period_end`, `created_at`) VALUES
(1, 6, 1, 1, '1250.00', 'approved', '2026-11-01', '2026-11-30', '2026-11-23 07:00:00'),
(2, 7, 1, 1, '980.00', 'approved', '2026-11-01', '2026-11-30', '2026-11-23 07:00:00'),
(3, 8, 2, 2, '500.00', 'paid', '2026-11-01', '2026-11-30', '2026-11-23 07:00:00'),
(4, 9, 2, 3, '500.00', 'paid', '2026-11-01', '2026-11-30', '2026-11-23 07:00:00'),
(5, 6, 3, 1, '1000.00', 'accrued', '2026-11-01', '2026-11-30', '2026-11-24 06:00:00'),
(6, 10, 2, 2, '500.00', 'accrued', '2026-11-01', '2026-11-30', '2026-11-24 06:00:00'),
(7, 8, 3, 2, '1000.00', 'approved', '2026-11-01', '2026-11-30', '2026-11-24 06:00:00'),
(8, 7, 2, 1, '500.00', 'paid', '2026-11-01', '2026-11-30', '2026-11-23 07:00:00');

-- --------------------------------------------------------

--
-- Структура таблицы `bonus_types`
--

CREATE TABLE `bonus_types` (
  `bonus_type_id` int UNSIGNED NOT NULL,
  `name` varchar(100) NOT NULL,
  `calc_method` enum('percent','fixed') NOT NULL,
  `rate` decimal(10,2) NOT NULL,
  `active` tinyint(1) NOT NULL DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `bonus_types`
--

INSERT INTO `bonus_types` (`bonus_type_id`, `name`, `calc_method`, `rate`, `active`) VALUES
(1, 'Процент от выручки', 'percent', '5.00', 1),
(2, 'Фикс за смену', 'fixed', '500.00', 1),
(3, 'Бонус за качество', 'fixed', '1000.00', 1),
(4, 'Наставничество', 'percent', '2.00', 0);

-- --------------------------------------------------------

--
-- Структура таблицы `customers`
--

CREATE TABLE `customers` (
  `customer_id` int UNSIGNED NOT NULL,
  `full_name` varchar(150) NOT NULL,
  `phone` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Клиенты';

--
-- Дамп данных таблицы `customers`
--

INSERT INTO `customers` (`customer_id`, `full_name`, `phone`) VALUES
(1, 'Алексей Иванов', '+79010000101'),
(2, 'Мария Петрова', '+79010000102'),
(3, 'Сидоров С.С.', '+79001234567'),
(4, 'Елена Смирнова', '+79010000104'),
(5, 'Игорь Козлов', '+79010000105'),
(6, 'Анна Новикова', '+79010000106'),
(7, 'Сергей Морозов', '+79010000107'),
(8, 'Ольга Волкова', '+79010000108'),
(9, 'Никита Павлов', '+79010000109'),
(10, 'Татьяна Семёнова', '+79010000110'),
(11, 'Артём Фёдоров', '+79010000111'),
(12, 'Юлия Николаева', '+79010000112');

-- --------------------------------------------------------

--
-- Структура таблицы `days_off`
--

CREATE TABLE `days_off` (
  `day_off_id` int UNSIGNED NOT NULL,
  `user_id` int UNSIGNED NOT NULL,
  `off_date` date NOT NULL,
  `reason` varchar(255) DEFAULT NULL,
  `status` enum('requested','approved','rejected','cancelled') NOT NULL DEFAULT 'requested'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Отгулы';

--
-- Дамп данных таблицы `days_off`
--

INSERT INTO `days_off` (`day_off_id`, `user_id`, `off_date`, `reason`, `status`) VALUES
(1, 6, '2026-11-27', 'За переработку', 'approved'),
(2, 7, '2026-11-26', 'По семейным обстоятельствам', 'requested'),
(3, 8, '2026-11-30', 'Отгул за смену 22.11', 'approved'),
(4, 9, '2026-11-24', 'По болезни', 'rejected'),
(5, 10, '2026-11-28', 'За переработку', 'requested'),
(6, 6, '2026-11-18', 'Отгул за смену 15.11', 'approved');

-- --------------------------------------------------------

--
-- Структура таблицы `downtimes`
--

CREATE TABLE `downtimes` (
  `downtime_id` int UNSIGNED NOT NULL,
  `post_id` int UNSIGNED NOT NULL,
  `reason` varchar(255) NOT NULL,
  `started_at` datetime NOT NULL,
  `ended_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `downtimes`
--

INSERT INTO `downtimes` (`downtime_id`, `post_id`, `reason`, `started_at`, `ended_at`) VALUES
(1, 8, 'Отказ насоса высокого давления', '2026-11-24 07:30:00', NULL),
(2, 10, 'Плановое ТО', '2026-11-23 08:00:00', NULL),
(3, 5, 'Простой из-за отключения воды', '2026-11-21 14:00:00', '2026-11-21 16:30:00'),
(4, 2, 'Ожидание запчасти', '2026-11-20 09:00:00', '2026-11-20 11:00:00');

-- --------------------------------------------------------

--
-- Структура таблицы `locations`
--

CREATE TABLE `locations` (
  `location_id` int UNSIGNED NOT NULL,
  `name` varchar(120) NOT NULL,
  `address` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Точки сети автомоек';

--
-- Дамп данных таблицы `locations`
--

INSERT INTO `locations` (`location_id`, `name`, `address`) VALUES
(1, 'Северная', 'г. Москва, пр. Мира, 88'),
(2, 'Южная', 'г. Москва, ул. Гагарина, 5'),
(3, 'Центральная', 'г. Москва, ул. Ленина, 12');

-- --------------------------------------------------------

--
-- Структура таблицы `materials`
--

CREATE TABLE `materials` (
  `material_id` int UNSIGNED NOT NULL,
  `name` varchar(120) NOT NULL,
  `unit` enum('l','ml','kg','g','pcs') NOT NULL DEFAULT 'l',
  `minimum_stock` decimal(10,3) NOT NULL DEFAULT '0.000'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `materials`
--

INSERT INTO `materials` (`material_id`, `name`, `unit`, `minimum_stock`) VALUES
(1, 'Автошампунь', 'l', '10.000'),
(2, 'Воск жидкий', 'l', '5.000'),
(3, 'Активная пена', 'l', '15.000'),
(4, 'Очиститель дисков', 'l', '5.000'),
(5, 'Чернитель шин', 'l', '3.000'),
(6, 'Химия для химчистки', 'l', '8.000'),
(7, 'Полироль абразивная', 'l', '3.000'),
(8, 'Микрофибра 40x40', 'pcs', '10.000'),
(9, 'Перчатки нитриловые', 'pcs', '50.000'),
(10, 'Вода умягчённая', 'l', '500.000');

-- --------------------------------------------------------

--
-- Структура таблицы `movements`
--

CREATE TABLE `movements` (
  `movement_id` bigint UNSIGNED NOT NULL,
  `location_id` int UNSIGNED NOT NULL,
  `material_id` int UNSIGNED NOT NULL,
  `order_item_id` int UNSIGNED DEFAULT NULL,
  `purchase_item_id` int UNSIGNED DEFAULT NULL,
  `type` enum('in','out','adjust') NOT NULL,
  `quantity` decimal(10,3) NOT NULL,
  `occurred_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `movements`
--

INSERT INTO `movements` (`movement_id`, `location_id`, `material_id`, `order_item_id`, `purchase_item_id`, `type`, `quantity`, `occurred_at`) VALUES
(1, 1, 1, NULL, 1, 'in', '50.000', '2026-11-19 11:00:00'),
(2, 1, 3, NULL, 2, 'in', '60.000', '2026-11-19 11:00:00'),
(3, 1, 10, NULL, 3, 'in', '2000.000', '2026-11-19 11:00:00'),
(4, 1, 2, NULL, 4, 'in', '20.000', '2026-11-20 06:00:00'),
(5, 1, 6, NULL, 5, 'in', '25.000', '2026-11-20 06:00:00'),
(6, 2, 4, NULL, 7, 'in', '15.000', '2026-11-19 09:00:00'),
(7, 2, 7, NULL, 8, 'in', '8.000', '2026-11-19 09:00:00'),
(8, 3, 9, NULL, 9, 'in', '200.000', '2026-11-22 07:00:00'),
(9, 3, 8, NULL, 10, 'in', '12.000', '2026-11-22 07:00:00'),
(10, 1, 1, 3, NULL, 'out', '0.400', '2026-11-20 06:30:00'),
(11, 1, 10, 3, NULL, 'out', '45.000', '2026-11-20 06:30:00'),
(12, 1, 1, 1, NULL, 'out', '0.500', '2026-11-20 07:40:00'),
(13, 1, 3, 2, NULL, 'out', '0.600', '2026-11-25 06:30:00'),
(14, 1, 2, 5, NULL, 'out', '0.200', '2026-11-20 08:45:00'),
(15, 2, 1, 6, NULL, 'out', '0.400', '2026-11-21 06:30:00'),
(16, 2, 3, 8, NULL, 'out', '0.500', '2026-11-21 07:20:00'),
(17, 3, 6, 13, NULL, 'out', '0.500', '2026-11-22 07:00:00'),
(18, 3, 1, 25, NULL, 'out', '0.400', '2026-11-22 07:45:00'),
(19, 1, 8, 4, NULL, 'out', '1.000', '2026-11-20 06:35:00'),
(20, 1, 8, NULL, NULL, 'adjust', '1.000', '2026-11-23 15:00:00');

-- --------------------------------------------------------

--
-- Структура таблицы `orders`
--

CREATE TABLE `orders` (
  `order_id` int UNSIGNED NOT NULL,
  `customer_id` int UNSIGNED NOT NULL,
  `vehicle_id` int UNSIGNED NOT NULL,
  `location_id` int UNSIGNED NOT NULL,
  `shift_id` int UNSIGNED DEFAULT NULL,
  `status` enum('created','queued','in_progress','done','cancelled') NOT NULL DEFAULT 'created',
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `started_at` datetime DEFAULT NULL,
  `completed_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `orders`
--

INSERT INTO `orders` (`order_id`, `customer_id`, `vehicle_id`, `location_id`, `shift_id`, `status`, `created_at`, `started_at`, `completed_at`) VALUES
(1041, 3, 2, 1, 2, 'done', '2026-11-20 06:50:00', '2026-11-20 10:00:00', '2026-11-20 10:45:00'),
(1042, 3, 1, 1, 6, 'in_progress', '2026-11-25 05:40:00', '2026-11-25 09:05:00', NULL),
(1043, 1, 3, 1, 1, 'done', '2026-11-20 05:55:00', '2026-11-20 09:05:00', '2026-11-20 09:35:00'),
(1044, 2, 4, 1, 2, 'done', '2026-11-20 07:50:00', '2026-11-20 11:00:00', '2026-11-20 11:50:00'),
(1045, 4, 5, 2, 3, 'done', '2026-11-21 06:05:00', '2026-11-21 09:15:00', '2026-11-21 09:35:00'),
(1046, 5, 6, 2, 3, 'done', '2026-11-21 06:55:00', '2026-11-21 10:05:00', '2026-11-21 10:25:00'),
(1047, 6, 7, 2, 3, 'done', '2026-11-21 07:50:00', '2026-11-21 11:00:00', '2026-11-21 11:50:00'),
(1048, 7, 8, 1, 1, 'done', '2026-11-20 08:50:00', '2026-11-20 12:00:00', '2026-11-20 12:50:00'),
(1049, 8, 9, 1, 2, 'done', '2026-11-20 09:20:00', '2026-11-20 12:30:00', '2026-11-20 13:10:00'),
(1050, 9, 10, 1, 1, 'done', '2026-11-20 10:40:00', '2026-11-20 13:50:00', '2026-11-20 14:30:00'),
(1051, 10, 11, 3, 4, 'done', '2026-11-22 06:00:00', '2026-11-22 09:10:00', '2026-11-22 10:00:00'),
(1052, 10, 12, 3, 4, 'done', '2026-11-22 07:20:00', '2026-11-22 10:30:00', '2026-11-22 10:50:00'),
(1053, 11, 13, 2, 7, 'in_progress', '2026-11-25 05:10:00', '2026-11-25 08:25:00', NULL),
(1054, 12, 14, 3, 8, 'in_progress', '2026-11-25 05:20:00', '2026-11-25 08:35:00', NULL),
(1055, 4, 5, 1, NULL, 'queued', '2026-11-25 05:40:00', NULL, NULL),
(1056, 5, 6, 1, NULL, 'queued', '2026-11-25 05:55:00', NULL, NULL),
(1057, 7, 8, 2, NULL, 'queued', '2026-11-25 06:05:00', NULL, NULL),
(1058, 9, 10, 3, NULL, 'queued', '2026-11-25 06:10:00', NULL, NULL),
(1059, 11, 13, 1, NULL, 'created', '2026-11-25 06:20:00', NULL, NULL),
(1060, 12, 15, 3, NULL, 'created', '2026-11-25 06:30:00', NULL, NULL),
(1061, 1, 3, 1, NULL, 'cancelled', '2026-11-25 06:40:00', NULL, NULL),
(1062, 2, 4, 3, 4, 'done', '2026-11-22 08:10:00', '2026-11-22 11:20:00', '2026-11-22 12:00:00');

-- --------------------------------------------------------

--
-- Структура таблицы `order_items`
--

CREATE TABLE `order_items` (
  `order_item_id` int UNSIGNED NOT NULL,
  `order_id` int UNSIGNED NOT NULL,
  `tariff_id` int UNSIGNED NOT NULL,
  `quantity` smallint UNSIGNED NOT NULL DEFAULT '1',
  `unit_price` decimal(10,2) NOT NULL COMMENT 'цена на момент продажи'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `order_items`
--

INSERT INTO `order_items` (`order_item_id`, `order_id`, `tariff_id`, `quantity`, `unit_price`) VALUES
(1, 1041, 1, 1, '450.00'),
(2, 1042, 2, 1, '850.00'),
(3, 1043, 2, 1, '1200.00'),
(4, 1043, 7, 1, '250.00'),
(5, 1044, 3, 1, '1800.00'),
(6, 1045, 1, 1, '500.00'),
(7, 1046, 1, 1, '500.00'),
(8, 1046, 8, 1, '800.00'),
(9, 1047, 2, 1, '1200.00'),
(10, 1048, 3, 1, '1800.00'),
(11, 1049, 1, 1, '500.00'),
(12, 1050, 2, 1, '1200.00'),
(13, 1051, 4, 1, '4500.00'),
(14, 1052, 1, 1, '500.00'),
(15, 1052, 9, 1, '1000.00'),
(16, 1053, 2, 1, '1200.00'),
(17, 1054, 5, 1, '7000.00'),
(18, 1055, 1, 1, '500.00'),
(19, 1056, 1, 1, '500.00'),
(20, 1057, 2, 1, '1200.00'),
(21, 1058, 1, 1, '500.00'),
(22, 1059, 2, 1, '1200.00'),
(23, 1060, 4, 1, '4500.00'),
(24, 1061, 1, 1, '500.00'),
(25, 1062, 2, 1, '1200.00'),
(26, 1062, 7, 1, '250.00');

-- --------------------------------------------------------

--
-- Структура таблицы `posts`
--

CREATE TABLE `posts` (
  `post_id` int UNSIGNED NOT NULL,
  `location_id` int UNSIGNED NOT NULL,
  `post_number` smallint UNSIGNED NOT NULL,
  `type` enum('self_service','manual','automatic') NOT NULL,
  `status` enum('available','busy','maintenance','offline') NOT NULL DEFAULT 'available'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Посты мойки; номер уникален в пределах точки';

--
-- Дамп данных таблицы `posts`
--

INSERT INTO `posts` (`post_id`, `location_id`, `post_number`, `type`, `status`) VALUES
(1, 1, 1, 'automatic', 'available'),
(2, 1, 2, 'manual', 'busy'),
(3, 1, 3, 'automatic', 'busy'),
(4, 1, 4, 'self_service', 'available'),
(5, 2, 1, 'automatic', 'busy'),
(6, 2, 2, 'manual', 'available'),
(7, 2, 3, 'manual', 'available'),
(8, 2, 4, 'self_service', 'offline'),
(9, 3, 1, 'automatic', 'busy'),
(10, 3, 2, 'manual', 'maintenance'),
(11, 3, 3, 'self_service', 'available'),
(12, 3, 4, 'self_service', 'available');

-- --------------------------------------------------------

--
-- Структура таблицы `purchases`
--

CREATE TABLE `purchases` (
  `purchase_id` int UNSIGNED NOT NULL,
  `location_id` int UNSIGNED NOT NULL,
  `supplier_id` int UNSIGNED NOT NULL,
  `created_by_user_id` int UNSIGNED NOT NULL,
  `status` enum('draft','ordered','received','cancelled') NOT NULL DEFAULT 'draft',
  `ordered_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `received_at` datetime DEFAULT NULL,
  `total_amount` decimal(12,2) NOT NULL DEFAULT '0.00'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `purchases`
--

INSERT INTO `purchases` (`purchase_id`, `location_id`, `supplier_id`, `created_by_user_id`, `status`, `ordered_at`, `received_at`, `total_amount`) VALUES
(1, 1, 1, 4, 'received', '2026-11-19 07:00:00', '2026-11-19 14:00:00', '33000.00'),
(2, 1, 2, 4, 'received', '2026-11-19 07:30:00', '2026-11-20 09:00:00', '24250.00'),
(3, 2, 1, 5, 'ordered', '2026-11-24 09:00:00', NULL, '5200.00'),
(4, 2, 3, 5, 'received', '2026-11-18 06:00:00', '2026-11-19 12:00:00', '13300.00'),
(5, 3, 4, 4, 'draft', '2026-11-25 06:00:00', NULL, '1440.00'),
(6, 3, 2, 5, 'received', '2026-11-21 08:00:00', '2026-11-22 10:00:00', '3120.00');

-- --------------------------------------------------------

--
-- Структура таблицы `purchase_items`
--

CREATE TABLE `purchase_items` (
  `purchase_item_id` int UNSIGNED NOT NULL,
  `purchase_id` int UNSIGNED NOT NULL,
  `material_id` int UNSIGNED NOT NULL,
  `quantity` decimal(10,3) NOT NULL,
  `unit_price` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `purchase_items`
--

INSERT INTO `purchase_items` (`purchase_item_id`, `purchase_id`, `material_id`, `quantity`, `unit_price`) VALUES
(1, 1, 1, '50.000', '220.00'),
(2, 1, 3, '60.000', '300.00'),
(3, 1, 10, '2000.000', '2.00'),
(4, 2, 2, '20.000', '450.00'),
(5, 2, 6, '25.000', '610.00'),
(6, 3, 5, '10.000', '520.00'),
(7, 4, 4, '15.000', '380.00'),
(8, 4, 7, '8.000', '950.00'),
(9, 6, 9, '200.000', '12.00'),
(10, 6, 8, '12.000', '60.00'),
(11, 5, 8, '24.000', '60.00');

-- --------------------------------------------------------

--
-- Структура таблицы `queue`
--

CREATE TABLE `queue` (
  `queue_entry_id` int UNSIGNED NOT NULL,
  `order_id` int UNSIGNED NOT NULL,
  `status` enum('waiting','called','serving','done','cancelled') NOT NULL DEFAULT 'waiting',
  `entered_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `called_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Очередь; одна запись на заказ';

--
-- Дамп данных таблицы `queue`
--

INSERT INTO `queue` (`queue_entry_id`, `order_id`, `status`, `entered_at`, `called_at`) VALUES
(1, 1055, 'waiting', '2026-11-25 05:40:00', NULL),
(2, 1056, 'waiting', '2026-11-25 05:55:00', NULL),
(3, 1057, 'waiting', '2026-11-25 06:05:00', NULL),
(4, 1058, 'waiting', '2026-11-25 06:10:00', NULL),
(5, 1042, 'serving', '2026-11-25 05:10:00', '2026-11-25 08:20:00'),
(6, 1053, 'serving', '2026-11-25 05:15:00', '2026-11-25 08:25:00'),
(7, 1054, 'serving', '2026-11-25 05:20:00', '2026-11-25 08:35:00'),
(8, 1041, 'done', '2026-11-20 06:30:00', '2026-11-20 09:40:00');

-- --------------------------------------------------------

--
-- Структура таблицы `requests`
--

CREATE TABLE `requests` (
  `request_id` int UNSIGNED NOT NULL,
  `order_item_id` int UNSIGNED NOT NULL,
  `assigned_user_id` int UNSIGNED DEFAULT NULL,
  `status` enum('new','assigned','in_progress','done','cancelled') NOT NULL DEFAULT 'new',
  `notes` text,
  `photo_url` varchar(255) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `completed_at` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Заявки на допработы; одна на строку заказа';

--
-- Дамп данных таблицы `requests`
--

INSERT INTO `requests` (`request_id`, `order_item_id`, `assigned_user_id`, `status`, `notes`, `photo_url`, `created_at`, `completed_at`) VALUES
(1, 2, 6, 'in_progress', 'Полировка капота перед мойкой', '/files/req1.jpg', '2026-11-25 06:10:00', NULL),
(2, 16, 8, 'assigned', 'Дополнительная уборка багажника', NULL, '2026-11-25 05:30:00', NULL),
(3, 17, 8, 'in_progress', 'Полировка в два прохода', '/files/req3.jpg', '2026-11-25 05:40:00', NULL),
(4, 4, 7, 'done', 'Чернение шин выполнено', NULL, '2026-11-20 06:40:00', '2026-11-20 12:00:00'),
(5, 8, 8, 'done', 'Антидождь нанесён', NULL, '2026-11-21 07:30:00', '2026-11-21 12:30:00'),
(6, 13, 9, 'done', 'Химчистка переднего ряда', '/files/req6.jpg', '2026-11-22 06:20:00', '2026-11-22 11:00:00'),
(7, 20, NULL, 'new', 'Ожидает назначения мастера', NULL, '2026-11-25 06:10:00', NULL),
(8, 22, NULL, 'new', 'Ожидает назначения мастера', NULL, '2026-11-25 06:25:00', NULL),
(9, 15, 9, 'done', 'Озонирование завершено', NULL, '2026-11-22 07:40:00', '2026-11-22 11:30:00'),
(10, 26, 10, 'cancelled', 'Клиент отменил допработу', NULL, '2026-11-22 08:30:00', NULL);

-- --------------------------------------------------------

--
-- Структура таблицы `roles`
--

CREATE TABLE `roles` (
  `role_id` tinyint UNSIGNED NOT NULL,
  `name` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Роли доступа';

--
-- Дамп данных таблицы `roles`
--

INSERT INTO `roles` (`role_id`, `name`) VALUES
(1, 'Администратор'),
(2, 'Диспетчер'),
(4, 'Мастер / оператор'),
(3, 'Менеджер');

-- --------------------------------------------------------

--
-- Структура таблицы `services`
--

CREATE TABLE `services` (
  `service_id` int UNSIGNED NOT NULL,
  `name` varchar(120) NOT NULL,
  `kind` enum('wash','dry_cleaning','polish','extra') NOT NULL COMMENT 'мойка / химчистка / полировка / доп.',
  `active` tinyint(1) NOT NULL DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Справочник услуг';

--
-- Дамп данных таблицы `services`
--

INSERT INTO `services` (`service_id`, `name`, `kind`, `active`) VALUES
(1, 'Экспресс-мойка', 'wash', 1),
(2, 'Комплекс: кузов + салон', 'wash', 1),
(3, 'Химчистка салона', 'dry_cleaning', 1),
(4, 'Полировка кузова', 'polish', 1),
(5, 'Мойка двигателя', 'extra', 1),
(6, 'Чернение шин', 'extra', 1),
(7, 'Антидождь', 'extra', 1),
(8, 'Озонирование', 'dry_cleaning', 1);

-- --------------------------------------------------------

--
-- Структура таблицы `shifts`
--

CREATE TABLE `shifts` (
  `shift_id` int UNSIGNED NOT NULL,
  `post_id` int UNSIGNED NOT NULL,
  `user_id` int UNSIGNED DEFAULT NULL COMMENT 'оператор; NULL — смена не укомплектована',
  `schedule_id` int UNSIGNED DEFAULT NULL,
  `starts_at` datetime NOT NULL,
  `ends_at` datetime NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `shifts`
--

INSERT INTO `shifts` (`shift_id`, `post_id`, `user_id`, `schedule_id`, `starts_at`, `ends_at`) VALUES
(1, 1, 6, 1, '2026-11-20 08:00:00', '2026-11-20 20:00:00'),
(2, 2, 7, 2, '2026-11-20 08:00:00', '2026-11-20 20:00:00'),
(3, 5, 8, 3, '2026-11-21 08:00:00', '2026-11-21 20:00:00'),
(4, 9, 9, 4, '2026-11-22 08:00:00', '2026-11-22 20:00:00'),
(5, 2, 7, 2, '2026-11-25 08:00:00', '2026-11-25 20:00:00'),
(6, 3, 6, 1, '2026-11-25 08:00:00', '2026-11-25 20:00:00'),
(7, 5, 8, 3, '2026-11-25 08:00:00', '2026-11-25 20:00:00'),
(8, 9, 9, 4, '2026-11-25 08:00:00', '2026-11-25 20:00:00'),
(9, 1, 6, 1, '2026-11-26 08:00:00', '2026-11-26 20:00:00'),
(10, 6, 10, 5, '2026-11-26 00:00:00', '2026-11-26 23:59:59'),
(11, 11, NULL, NULL, '2026-11-26 08:00:00', '2026-11-26 20:00:00');

-- --------------------------------------------------------

--
-- Структура таблицы `suppliers`
--

CREATE TABLE `suppliers` (
  `supplier_id` int UNSIGNED NOT NULL,
  `name` varchar(120) NOT NULL,
  `contact_name` varchar(150) DEFAULT NULL,
  `phone` varchar(20) DEFAULT NULL,
  `active` tinyint(1) NOT NULL DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Поставщики';

--
-- Дамп данных таблицы `suppliers`
--

INSERT INTO `suppliers` (`supplier_id`, `name`, `contact_name`, `phone`, `active`) VALUES
(1, 'ХимАвтоСнаб', 'Ковалёв А.', '+74951000001', 1),
(2, 'CleanPro Group', 'Лебедева М.', '+74951000002', 1),
(3, 'АвтоХимия Опт', 'Орлов Д.', '+74951000003', 1),
(4, 'Микрофибра-Трейд', 'Сомова Е.', '+74951000004', 0);

-- --------------------------------------------------------

--
-- Структура таблицы `tariffs`
--

CREATE TABLE `tariffs` (
  `tariff_id` int UNSIGNED NOT NULL,
  `service_id` int UNSIGNED NOT NULL,
  `name` varchar(100) NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `valid_from` date NOT NULL,
  `valid_to` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `tariffs`
--

INSERT INTO `tariffs` (`tariff_id`, `service_id`, `name`, `price`, `valid_from`, `valid_to`) VALUES
(1, 1, 'Экспресс-мойка', '500.00', '2026-01-01', NULL),
(2, 2, 'Комплекс стандарт', '1200.00', '2026-01-01', NULL),
(3, 2, 'Комплекс премиум', '1800.00', '2026-01-01', NULL),
(4, 3, 'Химчистка салона', '4500.00', '2026-01-01', NULL),
(5, 4, 'Полировка кузова', '7000.00', '2026-01-01', NULL),
(6, 5, 'Мойка двигателя', '900.00', '2026-01-01', NULL),
(7, 6, 'Чернение шин', '250.00', '2026-01-01', NULL),
(8, 7, 'Антидождь', '800.00', '2026-01-01', NULL),
(9, 8, 'Озонирование', '1000.00', '2026-01-01', NULL),
(10, 1, 'Экспресс-мойка ночная', '400.00', '2026-01-01', '2026-12-31');

-- --------------------------------------------------------

--
-- Структура таблицы `users`
--

CREATE TABLE `users` (
  `user_id` int UNSIGNED NOT NULL,
  `role_id` tinyint UNSIGNED NOT NULL,
  `full_name` varchar(150) NOT NULL,
  `email` varchar(255) NOT NULL,
  `password_hash` char(60) NOT NULL COMMENT 'bcrypt-хеш, открытых паролей нет',
  `active` tinyint(1) NOT NULL DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `users`
--

INSERT INTO `users` (`user_id`, `role_id`, `full_name`, `email`, `password_hash`, `active`) VALUES
(1, 1, 'Администратор Системы', 'admin@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(2, 2, 'Ирина Соколова', 'dispatch1@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(3, 2, 'Павел Орлов', 'dispatch2@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(4, 3, 'Наталья Крылова', 'manager1@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(5, 3, 'Дмитрий Захаров', 'manager2@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(6, 4, 'Петров Пётр', 'master1@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(7, 4, 'Сидоров Сергей', 'master2@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(8, 4, 'Иванов Иван', 'master3@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(9, 4, 'Кузнецова Ольга', 'master4@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1),
(10, 4, 'Гусев Роман', 'master5@washflow.ru', '$2a$10$N9qo8uLOickgx2ZMRZoMye8fOsiTWZqYtkxvXkKm8BMzjT7t/vIdq', 1);

-- --------------------------------------------------------

--
-- Структура таблицы `vehicles`
--

CREATE TABLE `vehicles` (
  `vehicle_id` int UNSIGNED NOT NULL,
  `customer_id` int UNSIGNED NOT NULL,
  `registration_number` varchar(15) NOT NULL,
  `make` varchar(60) NOT NULL,
  `model` varchar(60) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci COMMENT='Автомобили клиентов';

--
-- Дамп данных таблицы `vehicles`
--

INSERT INTO `vehicles` (`vehicle_id`, `customer_id`, `registration_number`, `make`, `model`) VALUES
(1, 3, 'А123ВС77', 'Toyota', 'Camry'),
(2, 3, 'В456ЕК50', 'Kia', 'Rio'),
(3, 1, 'В777ОР77', 'BMW', 'X5'),
(4, 2, 'Е456КХ79', 'Hyundai', 'Solaris'),
(5, 4, 'М567РТ77', 'Volkswagen', 'Polo'),
(6, 5, 'Н890УХ79', 'Skoda', 'Octavia'),
(7, 6, 'О123АА75', 'Lada', 'Vesta'),
(8, 7, 'Р345ЕК77', 'Renault', 'Duster'),
(9, 8, 'С678ММ79', 'Mazda', 'CX-5'),
(10, 9, 'Т901НО75', 'Ford', 'Focus'),
(11, 10, 'У234СК77', 'Mercedes-Benz', 'E-class'),
(12, 10, 'Х567ТВ79', 'Audi', 'A4'),
(13, 11, 'Ц890ШЕ75', 'Nissan', 'Qashqai'),
(14, 12, 'Ш123ЮЯ77', 'Honda', 'CR-V'),
(15, 12, 'Я456ФХ79', 'Tesla', 'Model 3');

-- --------------------------------------------------------

--
-- Структура таблицы `work_schedules`
--

CREATE TABLE `work_schedules` (
  `schedule_id` int UNSIGNED NOT NULL,
  `user_id` int UNSIGNED NOT NULL,
  `pattern` enum('2/2','24h') NOT NULL COMMENT '2/2 — два через два; 24h — круглосуточно',
  `cycle_start` date NOT NULL,
  `time_start` time NOT NULL DEFAULT '08:00:00',
  `time_end` time NOT NULL DEFAULT '20:00:00',
  `valid_from` date NOT NULL,
  `valid_to` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- Дамп данных таблицы `work_schedules`
--

INSERT INTO `work_schedules` (`schedule_id`, `user_id`, `pattern`, `cycle_start`, `time_start`, `time_end`, `valid_from`, `valid_to`) VALUES
(1, 6, '2/2', '2026-11-24', '08:00:00', '20:00:00', '2026-11-01', NULL),
(2, 7, '2/2', '2026-11-25', '08:00:00', '20:00:00', '2026-11-01', NULL),
(3, 8, '2/2', '2026-11-24', '20:00:00', '08:00:00', '2026-11-01', NULL),
(4, 9, '2/2', '2026-11-25', '08:00:00', '20:00:00', '2026-11-01', NULL),
(5, 10, '24h', '2026-11-23', '00:00:00', '23:59:59', '2026-11-01', NULL);

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `bonuses`
--
ALTER TABLE `bonuses`
  ADD PRIMARY KEY (`bonus_id`),
  ADD UNIQUE KEY `uq_bonuses_unique` (`user_id`,`bonus_type_id`,`location_id`,`period_start`,`period_end`),
  ADD KEY `ix_bonuses_location` (`location_id`,`status`),
  ADD KEY `ix_bonuses_type` (`bonus_type_id`);

--
-- Индексы таблицы `bonus_types`
--
ALTER TABLE `bonus_types`
  ADD PRIMARY KEY (`bonus_type_id`),
  ADD UNIQUE KEY `uq_bonus_types_name` (`name`);

--
-- Индексы таблицы `customers`
--
ALTER TABLE `customers`
  ADD PRIMARY KEY (`customer_id`),
  ADD UNIQUE KEY `uq_customers_phone` (`phone`);

--
-- Индексы таблицы `days_off`
--
ALTER TABLE `days_off`
  ADD PRIMARY KEY (`day_off_id`),
  ADD UNIQUE KEY `uq_days_off_user_date` (`user_id`,`off_date`);

--
-- Индексы таблицы `downtimes`
--
ALTER TABLE `downtimes`
  ADD PRIMARY KEY (`downtime_id`),
  ADD KEY `ix_downtimes_post` (`post_id`,`started_at`);

--
-- Индексы таблицы `locations`
--
ALTER TABLE `locations`
  ADD PRIMARY KEY (`location_id`);

--
-- Индексы таблицы `materials`
--
ALTER TABLE `materials`
  ADD PRIMARY KEY (`material_id`);

--
-- Индексы таблицы `movements`
--
ALTER TABLE `movements`
  ADD PRIMARY KEY (`movement_id`),
  ADD KEY `ix_movements_location` (`location_id`,`occurred_at`),
  ADD KEY `ix_movements_material` (`material_id`),
  ADD KEY `ix_movements_order_item` (`order_item_id`),
  ADD KEY `ix_movements_purchase_item` (`purchase_item_id`);

--
-- Индексы таблицы `orders`
--
ALTER TABLE `orders`
  ADD PRIMARY KEY (`order_id`),
  ADD KEY `ix_orders_customer` (`customer_id`),
  ADD KEY `ix_orders_vehicle` (`vehicle_id`),
  ADD KEY `ix_orders_location` (`location_id`,`status`),
  ADD KEY `ix_orders_shift` (`shift_id`);

--
-- Индексы таблицы `order_items`
--
ALTER TABLE `order_items`
  ADD PRIMARY KEY (`order_item_id`),
  ADD KEY `ix_order_items_order` (`order_id`),
  ADD KEY `ix_order_items_tariff` (`tariff_id`);

--
-- Индексы таблицы `posts`
--
ALTER TABLE `posts`
  ADD PRIMARY KEY (`post_id`),
  ADD UNIQUE KEY `uq_posts_location_number` (`location_id`,`post_number`);

--
-- Индексы таблицы `purchases`
--
ALTER TABLE `purchases`
  ADD PRIMARY KEY (`purchase_id`),
  ADD KEY `ix_purchases_location` (`location_id`),
  ADD KEY `ix_purchases_supplier` (`supplier_id`),
  ADD KEY `ix_purchases_user` (`created_by_user_id`);

--
-- Индексы таблицы `purchase_items`
--
ALTER TABLE `purchase_items`
  ADD PRIMARY KEY (`purchase_item_id`),
  ADD UNIQUE KEY `uq_purchase_items_purchase_material` (`purchase_id`,`material_id`),
  ADD KEY `ix_purchase_items_material` (`material_id`);

--
-- Индексы таблицы `queue`
--
ALTER TABLE `queue`
  ADD PRIMARY KEY (`queue_entry_id`),
  ADD UNIQUE KEY `uq_queue_order` (`order_id`);

--
-- Индексы таблицы `requests`
--
ALTER TABLE `requests`
  ADD PRIMARY KEY (`request_id`),
  ADD UNIQUE KEY `uq_requests_order_item` (`order_item_id`),
  ADD KEY `ix_requests_user` (`assigned_user_id`,`status`);

--
-- Индексы таблицы `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`role_id`),
  ADD UNIQUE KEY `uq_roles_name` (`name`);

--
-- Индексы таблицы `services`
--
ALTER TABLE `services`
  ADD PRIMARY KEY (`service_id`);

--
-- Индексы таблицы `shifts`
--
ALTER TABLE `shifts`
  ADD PRIMARY KEY (`shift_id`),
  ADD KEY `ix_shifts_post` (`post_id`,`starts_at`),
  ADD KEY `ix_shifts_user` (`user_id`,`starts_at`),
  ADD KEY `ix_shifts_schedule` (`schedule_id`);

--
-- Индексы таблицы `suppliers`
--
ALTER TABLE `suppliers`
  ADD PRIMARY KEY (`supplier_id`),
  ADD UNIQUE KEY `uq_suppliers_name` (`name`);

--
-- Индексы таблицы `tariffs`
--
ALTER TABLE `tariffs`
  ADD PRIMARY KEY (`tariff_id`),
  ADD KEY `ix_tariffs_service` (`service_id`);

--
-- Индексы таблицы `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`user_id`),
  ADD UNIQUE KEY `uq_users_email` (`email`),
  ADD KEY `ix_users_role` (`role_id`);

--
-- Индексы таблицы `vehicles`
--
ALTER TABLE `vehicles`
  ADD PRIMARY KEY (`vehicle_id`),
  ADD UNIQUE KEY `uq_vehicles_reg_number` (`registration_number`),
  ADD KEY `ix_vehicles_customer` (`customer_id`);

--
-- Индексы таблицы `work_schedules`
--
ALTER TABLE `work_schedules`
  ADD PRIMARY KEY (`schedule_id`),
  ADD UNIQUE KEY `uq_schedules_user_from` (`user_id`,`valid_from`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `bonuses`
--
ALTER TABLE `bonuses`
  MODIFY `bonus_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT для таблицы `bonus_types`
--
ALTER TABLE `bonus_types`
  MODIFY `bonus_type_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `customers`
--
ALTER TABLE `customers`
  MODIFY `customer_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT для таблицы `days_off`
--
ALTER TABLE `days_off`
  MODIFY `day_off_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT для таблицы `downtimes`
--
ALTER TABLE `downtimes`
  MODIFY `downtime_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `locations`
--
ALTER TABLE `locations`
  MODIFY `location_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT для таблицы `materials`
--
ALTER TABLE `materials`
  MODIFY `material_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT для таблицы `movements`
--
ALTER TABLE `movements`
  MODIFY `movement_id` bigint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT для таблицы `orders`
--
ALTER TABLE `orders`
  MODIFY `order_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=1063;

--
-- AUTO_INCREMENT для таблицы `order_items`
--
ALTER TABLE `order_items`
  MODIFY `order_item_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=27;

--
-- AUTO_INCREMENT для таблицы `posts`
--
ALTER TABLE `posts`
  MODIFY `post_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT для таблицы `purchases`
--
ALTER TABLE `purchases`
  MODIFY `purchase_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT для таблицы `purchase_items`
--
ALTER TABLE `purchase_items`
  MODIFY `purchase_item_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT для таблицы `queue`
--
ALTER TABLE `queue`
  MODIFY `queue_entry_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT для таблицы `requests`
--
ALTER TABLE `requests`
  MODIFY `request_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT для таблицы `roles`
--
ALTER TABLE `roles`
  MODIFY `role_id` tinyint UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `services`
--
ALTER TABLE `services`
  MODIFY `service_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT для таблицы `shifts`
--
ALTER TABLE `shifts`
  MODIFY `shift_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=12;

--
-- AUTO_INCREMENT для таблицы `suppliers`
--
ALTER TABLE `suppliers`
  MODIFY `supplier_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `tariffs`
--
ALTER TABLE `tariffs`
  MODIFY `tariff_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT для таблицы `users`
--
ALTER TABLE `users`
  MODIFY `user_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT для таблицы `vehicles`
--
ALTER TABLE `vehicles`
  MODIFY `vehicle_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=16;

--
-- AUTO_INCREMENT для таблицы `work_schedules`
--
ALTER TABLE `work_schedules`
  MODIFY `schedule_id` int UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Ограничения внешнего ключа сохраненных таблиц
--

--
-- Ограничения внешнего ключа таблицы `bonuses`
--
ALTER TABLE `bonuses`
  ADD CONSTRAINT `fk_bonuses_location` FOREIGN KEY (`location_id`) REFERENCES `locations` (`location_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_bonuses_type` FOREIGN KEY (`bonus_type_id`) REFERENCES `bonus_types` (`bonus_type_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_bonuses_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `days_off`
--
ALTER TABLE `days_off`
  ADD CONSTRAINT `fk_days_off_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `downtimes`
--
ALTER TABLE `downtimes`
  ADD CONSTRAINT `fk_downtimes_post` FOREIGN KEY (`post_id`) REFERENCES `posts` (`post_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `movements`
--
ALTER TABLE `movements`
  ADD CONSTRAINT `fk_movements_item` FOREIGN KEY (`order_item_id`) REFERENCES `order_items` (`order_item_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_movements_location` FOREIGN KEY (`location_id`) REFERENCES `locations` (`location_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_movements_material` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_movements_purchase_item` FOREIGN KEY (`purchase_item_id`) REFERENCES `purchase_items` (`purchase_item_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `orders`
--
ALTER TABLE `orders`
  ADD CONSTRAINT `fk_orders_customer` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`customer_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_orders_location` FOREIGN KEY (`location_id`) REFERENCES `locations` (`location_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_orders_shift` FOREIGN KEY (`shift_id`) REFERENCES `shifts` (`shift_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_orders_vehicle` FOREIGN KEY (`vehicle_id`) REFERENCES `vehicles` (`vehicle_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `order_items`
--
ALTER TABLE `order_items`
  ADD CONSTRAINT `fk_order_items_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_order_items_tariff` FOREIGN KEY (`tariff_id`) REFERENCES `tariffs` (`tariff_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `posts`
--
ALTER TABLE `posts`
  ADD CONSTRAINT `fk_posts_location` FOREIGN KEY (`location_id`) REFERENCES `locations` (`location_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `purchases`
--
ALTER TABLE `purchases`
  ADD CONSTRAINT `fk_purchases_location` FOREIGN KEY (`location_id`) REFERENCES `locations` (`location_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_purchases_supplier` FOREIGN KEY (`supplier_id`) REFERENCES `suppliers` (`supplier_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_purchases_user` FOREIGN KEY (`created_by_user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `purchase_items`
--
ALTER TABLE `purchase_items`
  ADD CONSTRAINT `fk_purchase_items_material` FOREIGN KEY (`material_id`) REFERENCES `materials` (`material_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_purchase_items_purchase` FOREIGN KEY (`purchase_id`) REFERENCES `purchases` (`purchase_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `queue`
--
ALTER TABLE `queue`
  ADD CONSTRAINT `fk_queue_order` FOREIGN KEY (`order_id`) REFERENCES `orders` (`order_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `requests`
--
ALTER TABLE `requests`
  ADD CONSTRAINT `fk_requests_item` FOREIGN KEY (`order_item_id`) REFERENCES `order_items` (`order_item_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_requests_user` FOREIGN KEY (`assigned_user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `shifts`
--
ALTER TABLE `shifts`
  ADD CONSTRAINT `fk_shifts_post` FOREIGN KEY (`post_id`) REFERENCES `posts` (`post_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_shifts_schedule` FOREIGN KEY (`schedule_id`) REFERENCES `work_schedules` (`schedule_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_shifts_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `tariffs`
--
ALTER TABLE `tariffs`
  ADD CONSTRAINT `fk_tariffs_service` FOREIGN KEY (`service_id`) REFERENCES `services` (`service_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `fk_users_role` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `vehicles`
--
ALTER TABLE `vehicles`
  ADD CONSTRAINT `fk_vehicles_customer` FOREIGN KEY (`customer_id`) REFERENCES `customers` (`customer_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Ограничения внешнего ключа таблицы `work_schedules`
--
ALTER TABLE `work_schedules`
  ADD CONSTRAINT `fk_schedules_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

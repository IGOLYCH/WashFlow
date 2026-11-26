DROP FUNCTION IF EXISTS fn_post_load_min;
DELIMITER $$
CREATE FUNCTION fn_post_load_min (p_post_id INT UNSIGNED, p_from DATE, p_to DATE) RETURNS INT READS SQL DATA
BEGIN
  DECLARE v_min INT;
  SELECT COALESCE(SUM(TIMESTAMPDIFF(MINUTE, o.started_at, o.completed_at)), 0) INTO v_min
  FROM orders o JOIN shifts s ON s.shift_id = o.shift_id
  WHERE s.post_id = p_post_id
    AND o.status = 'done'
    AND DATE(o.completed_at) BETWEEN p_from AND p_to;
  RETURN v_min;
END$$
DELIMITER ;

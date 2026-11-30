-- phpMyAdmin SQL Dump
-- version 5.2.3
-- https://www.phpmyadmin.net/
--
-- Gép: mysql:3306
-- Létrehozás ideje: 2026. Nov 30. 10:05
-- Kiszolgáló verziója: 26.7.0
-- PHP verzió: 8.3.35

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `gymdb`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `lessons`
--

DROP TABLE IF EXISTS `lessons`;
CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Trainer` varchar(50) NOT NULL,
  `DurationMinutes` int NOT NULL,
  `Level` int NOT NULL,
  `RegTime` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;

--
-- A tábla adatainak kiíratása `lessons`
--

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('a45c519e-099e-4cd1-8a94-2d6637cc1121', 'Kata', 'Kitty', 12, 1, '2026-11-30 00:24:33'),
('ad6b0d70-ec93-11f1-9525-ba113ff19ff9', 'CrossFit Edzés', 'Nagy Péter', 45, 3, '2026-11-30 07:57:23'),
('ad6b0f89-ec93-11f1-9525-ba113ff19ff9', 'Spinning', 'Szabó Eszter', 50, 2, '2026-11-30 07:57:23'),
('ad6b0fc2-ec93-11f1-9525-ba113ff19ff9', 'Gerinctorna', 'Tóth Gábor', 60, 1, '2026-11-30 07:57:23'),
('ad6b0fe9-ec93-11f1-9525-ba113ff19ff9', 'HIIT Intervall', 'Horváth Dóra', 30, 3, '2026-11-30 07:57:23');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `lessons`
--
ALTER TABLE `lessons`
  ADD PRIMARY KEY (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 21, 2026 at 01:49 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.0.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `hotel`
--

DELIMITER $$
--
-- Functions
--
CREATE DEFINER=`root`@`localhost` FUNCTION `ukupno_placeno_za_gosta` (`p_gost_id` INT) RETURNS DECIMAL(10,2) DETERMINISTIC BEGIN
    DECLARE ukupno DECIMAL(10,2);
    SELECT IFNULL(SUM(p.iznos), 0) INTO ukupno
    FROM placanje p
    JOIN rezervacija r ON p.rezervacija_id = r.rezervacija_id
    WHERE r.gost_id = p_gost_id;
    RETURN ukupno;
END$$

DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `gost`
--

CREATE TABLE `gost` (
  `gost_id` int(11) UNSIGNED NOT NULL,
  `ime` varchar(45) NOT NULL,
  `prezime` varchar(45) NOT NULL,
  `broj_licne_karte` varchar(20) NOT NULL,
  `broj_telefona` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `gost`
--

INSERT INTO `gost` (`gost_id`, `ime`, `prezime`, `broj_licne_karte`, `broj_telefona`) VALUES
(1, 'Sumeja', 'Idrizović', '123456789', '061111111'),
(3, 'Ana', 'Jovanović', '456789123', '063333333'),
(4, 'Jovana', 'Kostić', '789123456', '064444444'),
(5, 'Petar', 'Milošević', '321654987', '065555555'),
(6, 'Lana', 'Stanković', '654987321', '066666666'),
(7, 'Nemanja', 'Popović', '147258369', '067777777'),
(8, 'Maja', 'Vuković', '963852741', '068888888'),
(9, 'Ivan', 'Ristić', '258369147', '069999999'),
(10, 'Teodora', 'Nikolić', '369741258', '060000000'),
(11, 'Binela', 'Honić', '111222333', '061222333'),
(12, 'Halilovic', 'Aldin', '111111111', '0622222222'),
(13, 'abdulahovic', 'nejla', '777777777', '0698789797'),
(14, 'sumeja', 'idrizovic', '123456', '060258695');

--
-- Triggers `gost`
--
DELIMITER $$
CREATE TRIGGER `trg_gost_ime_prezime` BEFORE INSERT ON `gost` FOR EACH ROW BEGIN
  IF NEW.ime IS NULL OR NEW.ime = '' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Ime ne moze biti prazno!';
  END IF;
  IF NEW.prezime IS NULL OR NEW.prezime = '' THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Prezime ne moze biti prazno!';
  END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `korisnik`
--

CREATE TABLE `korisnik` (
  `korisnik_id` int(10) UNSIGNED NOT NULL,
  `korisnicko_ime` varchar(50) NOT NULL,
  `lozinka` varchar(255) NOT NULL,
  `rola` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `korisnik`
--

INSERT INTO `korisnik` (`korisnik_id`, `korisnicko_ime`, `lozinka`, `rola`) VALUES
(1, 'sum', 'sumeja', 'osoblje'),
(2, 'ajtana', '123456', 'osoblje'),
(3, 'sumejaa', '123456', 'admin'),
(4, 'adela', '123456', 'admin'),
(6, 'adelaa', '123456', 'osoblje'),
(7, 'sumejaaa', '123456', 'osoblje'),
(9, 'summ', '123456', 'admin'),
(10, 'nejlaa', '123456', 'osoblje'),
(11, 'fadil', 'fadil', 'admin'),
(12, 'ana', 'ana123', 'osoblje'),
(13, 'marija', '1234', 'admin'),
(14, 'zejd', '12345', 'osoblje'),
(15, 'anesa', '123456', 'osoblje'),
(16, 'test1', '12345', 'osoblje'),
(17, 'test12', 'test12345', 'osoblje'),
(18, 'anesapr', 'anesapr', 'osoblje'),
(19, 'ano', '123456', 'admin'),
(20, 'anoo', '123456', 'osoblje'),
(21, 'anaa', 'ana123', 'admin');

-- --------------------------------------------------------

--
-- Table structure for table `placanje`
--

CREATE TABLE `placanje` (
  `placanje_id` int(11) UNSIGNED NOT NULL,
  `rezervacija_id` int(11) UNSIGNED NOT NULL,
  `iznos` decimal(10,2) UNSIGNED NOT NULL,
  `datum_placanja` date NOT NULL,
  `nacin_placanja` varchar(25) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `placanje`
--

INSERT INTO `placanje` (`placanje_id`, `rezervacija_id`, `iznos`, `datum_placanja`, `nacin_placanja`) VALUES
(1, 1, 500.00, '2025-01-05', 'kartica'),
(3, 3, 750.00, '2025-02-01', 'kartica'),
(4, 4, 200.00, '2025-02-09', 'gotovina'),
(5, 5, 1200.00, '2025-03-01', 'kartica'),
(6, 6, 900.00, '2025-03-05', 'kartica'),
(7, 7, 400.00, '2025-03-30', 'gotovina'),
(8, 8, 650.00, '2025-04-08', 'kartica'),
(9, 9, 250.00, '2025-04-30', 'gotovina'),
(10, 10, 1800.00, '2025-05-09', 'kartica'),
(11, 1, 12500.00, '2026-08-20', 'Gotovina'),
(12, 16, 2500.00, '2026-08-20', 'Gotovina');

-- --------------------------------------------------------

--
-- Table structure for table `recenzija`
--

CREATE TABLE `recenzija` (
  `recenzija_id` int(11) UNSIGNED NOT NULL,
  `gost_id` int(11) UNSIGNED NOT NULL,
  `rezervacija_id` int(11) UNSIGNED NOT NULL,
  `ocena` int(5) NOT NULL,
  `komentar` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `recenzija`
--

INSERT INTO `recenzija` (`recenzija_id`, `gost_id`, `rezervacija_id`, `ocena`, `komentar`) VALUES
(1, 1, 1, 5, 'Odlican boravak, soba cista i uredna.'),
(3, 3, 3, 5, 'Prezadovoljna sam uslugom i smestajem.'),
(4, 4, 4, 3, 'Soba je bila ok, ali je bilo malo bucno.'),
(5, 5, 5, 5, 'Sve preporuke, vraticu se ponovo.'),
(6, 6, 6, 4, 'Dobar odnos cene i kvaliteta.'),
(7, 7, 7, 2, 'Grejanje nije radilo kako treba.'),
(8, 8, 8, 5, 'Savrseno iskustvo, bez zamerki.'),
(9, 9, 9, 4, 'Lepa lokacija i udobni kreveti.'),
(10, 10, 10, 5, 'Izuzetno prijatno osoblje i cista soba.');

-- --------------------------------------------------------

--
-- Table structure for table `rezervacija`
--

CREATE TABLE `rezervacija` (
  `rezervacija_id` int(11) UNSIGNED NOT NULL,
  `gost_id` int(11) UNSIGNED NOT NULL,
  `soba_id` int(11) UNSIGNED NOT NULL,
  `datum_od` date NOT NULL,
  `datum_do` date NOT NULL,
  `status_rezervacije` varchar(25) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `rezervacija`
--

INSERT INTO `rezervacija` (`rezervacija_id`, `gost_id`, `soba_id`, `datum_od`, `datum_do`, `status_rezervacije`) VALUES
(1, 1, 1, '2025-01-10', '2025-01-15', 'Plaćeno'),
(3, 3, 3, '2025-02-01', '2025-02-05', 'u toku'),
(4, 4, 4, '2025-02-10', '2025-02-12', 'otkazana'),
(5, 5, 5, '2025-03-01', '2025-03-07', 'potvrdjena'),
(6, 6, 6, '2025-03-05', '2025-03-10', 'u toku'),
(7, 7, 7, '2025-04-01', '2025-04-05', 'potvrdjena'),
(8, 8, 8, '2025-04-10', '2025-04-15', 'potvrdjena'),
(9, 9, 9, '2025-05-01', '2025-05-03', 'otkazana'),
(10, 10, 10, '2025-05-10', '2025-05-20', 'potvrdjena'),
(11, 4, 5, '2026-06-19', '2026-06-20', 'Otkazana'),
(12, 1, 3, '2026-06-19', '2026-06-20', 'Otkazana'),
(13, 1, 8, '2026-06-19', '2026-06-20', 'Završena'),
(14, 1, 9, '2026-06-19', '2026-06-20', 'Aktivna'),
(15, 1, 11, '2026-06-19', '2026-06-20', 'Aktivna'),
(16, 12, 1, '2026-08-20', '2026-08-21', 'Plaćeno'),
(17, 1, 6, '2026-08-29', '2026-08-30', 'Završena'),
(18, 12, 1, '2026-11-26', '2026-11-27', 'Aktivna'),
(19, 12, 1, '2026-11-28', '2026-12-04', 'Aktivna'),
(20, 14, 3, '2026-12-22', '2026-12-24', 'Aktivna');

--
-- Triggers `rezervacija`
--
DELIMITER $$
CREATE TRIGGER `trg_rezervacija_soba_zauzeta` BEFORE INSERT ON `rezervacija` FOR EACH ROW BEGIN
  DECLARE broj INT;
  SELECT COUNT(*) INTO broj FROM rezervacija
  WHERE soba_id = NEW.soba_id AND NEW.datum_od < datum_do AND NEW.datum_do > datum_od;
  IF broj > 0 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Soba je vec zauzeta u izabranom periodu!';
  END IF;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_rezervacija_validacija_insert` BEFORE INSERT ON `rezervacija` FOR EACH ROW BEGIN
  DECLARE broj INT;

  IF NEW.datum_do <= NEW.datum_od THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Datum odlaska mora biti posle datuma dolaska!';
  END IF;

  IF LOWER(NEW.status_rezervacije) <> 'otkazana' THEN
    SELECT COUNT(*) INTO broj
    FROM `rezervacija`
    WHERE `soba_id` = NEW.soba_id
      AND LOWER(`status_rezervacije`) <> 'otkazana'
      AND NEW.datum_od < `datum_do`
      AND NEW.datum_do > `datum_od`;

    IF broj > 0 THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Soba je vec zauzeta u izabranom periodu!';
    END IF;
  END IF;
END
$$
DELIMITER ;
DELIMITER $$
CREATE TRIGGER `trg_rezervacija_validacija_update` BEFORE UPDATE ON `rezervacija` FOR EACH ROW BEGIN
  DECLARE broj INT;

  IF NEW.datum_do <= NEW.datum_od THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Datum odlaska mora biti posle datuma dolaska!';
  END IF;

  IF LOWER(NEW.status_rezervacije) <> 'otkazana' THEN
    SELECT COUNT(*) INTO broj
    FROM `rezervacija`
    WHERE `soba_id` = NEW.soba_id
      AND `rezervacija_id` <> NEW.rezervacija_id
      AND LOWER(`status_rezervacije`) <> 'otkazana'
      AND NEW.datum_od < `datum_do`
      AND NEW.datum_do > `datum_od`;

    IF broj > 0 THEN
      SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Soba je vec zauzeta u izabranom periodu!';
    END IF;
  END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Table structure for table `soba`
--

CREATE TABLE `soba` (
  `soba_id` int(11) UNSIGNED NOT NULL,
  `broj_sobe` int(11) UNSIGNED NOT NULL,
  `tip_sobe` varchar(45) NOT NULL,
  `cena_po_noci` decimal(10,2) UNSIGNED NOT NULL,
  `status` varchar(25) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `soba`
--

INSERT INTO `soba` (`soba_id`, `broj_sobe`, `tip_sobe`, `cena_po_noci`, `status`) VALUES
(1, 101, 'Jednokrevetna', 2500.00, 'slobodna'),
(2, 102, 'Jednokrevetna', 2500.00, 'zauzeta'),
(3, 103, 'Dvokrevetna', 4000.00, 'zauzeta'),
(4, 104, 'Dvokrevetna', 4000.00, 'zauzeta'),
(5, 201, 'Trokrevetna', 5500.00, 'zauzeta'),
(6, 202, 'Trokrevetna', 5500.00, 'zauzeta'),
(7, 301, 'Apartman', 8000.00, 'zauzeta'),
(8, 302, 'Apartman', 8000.00, 'zauzeta'),
(9, 401, 'Lux apartman', 12000.00, 'zauzeta'),
(10, 402, 'Lux apartman', 12000.00, 'zauzeta'),
(11, 405, 'Jednokrevetna', 2600.00, 'zauzeta'),
(12, 407, 'Jednokrevetna', 2750.00, 'slobodna'),
(13, 105, 'Jednokrevetna', 2500.00, 'slobodna');

--
-- Triggers `soba`
--
DELIMITER $$
CREATE TRIGGER `trg_soba_cena` BEFORE INSERT ON `soba` FOR EACH ROW BEGIN
  IF NEW.cena_po_noci <= 0 THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Cena sobe mora biti veca od 0!';
  END IF;
END
$$
DELIMITER ;

-- --------------------------------------------------------

--
-- Stand-in structure for view `vw_placanja_pregled`
-- (See below for the actual view)
--
CREATE TABLE `vw_placanja_pregled` (
`placanje_id` int(11) unsigned
,`ime` varchar(45)
,`prezime` varchar(45)
,`iznos` decimal(10,2) unsigned
,`datum_placanja` date
,`nacin_placanja` varchar(25)
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `vw_recenzije_pregled`
-- (See below for the actual view)
--
CREATE TABLE `vw_recenzije_pregled` (
`ime` varchar(45)
,`prezime` varchar(45)
,`ocena` int(5)
,`komentar` longtext
);

-- --------------------------------------------------------

--
-- Stand-in structure for view `vw_rezervacije_pregled`
-- (See below for the actual view)
--
CREATE TABLE `vw_rezervacije_pregled` (
`rezervacija_id` int(11) unsigned
,`ime` varchar(45)
,`prezime` varchar(45)
,`broj_sobe` int(11) unsigned
,`datum_od` date
,`datum_do` date
,`status_rezervacije` varchar(25)
);

-- --------------------------------------------------------

--
-- Structure for view `vw_placanja_pregled`
--
DROP TABLE IF EXISTS `vw_placanja_pregled`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_placanja_pregled`  AS SELECT `p`.`placanje_id` AS `placanje_id`, `g`.`ime` AS `ime`, `g`.`prezime` AS `prezime`, `p`.`iznos` AS `iznos`, `p`.`datum_placanja` AS `datum_placanja`, `p`.`nacin_placanja` AS `nacin_placanja` FROM ((`placanje` `p` join `rezervacija` `r` on(`p`.`rezervacija_id` = `r`.`rezervacija_id`)) join `gost` `g` on(`r`.`gost_id` = `g`.`gost_id`)) ;

-- --------------------------------------------------------

--
-- Structure for view `vw_recenzije_pregled`
--
DROP TABLE IF EXISTS `vw_recenzije_pregled`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_recenzije_pregled`  AS SELECT `g`.`ime` AS `ime`, `g`.`prezime` AS `prezime`, `r`.`ocena` AS `ocena`, `r`.`komentar` AS `komentar` FROM (`recenzija` `r` join `gost` `g` on(`r`.`gost_id` = `g`.`gost_id`)) ;

-- --------------------------------------------------------

--
-- Structure for view `vw_rezervacije_pregled`
--
DROP TABLE IF EXISTS `vw_rezervacije_pregled`;

CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY DEFINER VIEW `vw_rezervacije_pregled`  AS SELECT `r`.`rezervacija_id` AS `rezervacija_id`, `g`.`ime` AS `ime`, `g`.`prezime` AS `prezime`, `s`.`broj_sobe` AS `broj_sobe`, `r`.`datum_od` AS `datum_od`, `r`.`datum_do` AS `datum_do`, `r`.`status_rezervacije` AS `status_rezervacije` FROM ((`rezervacija` `r` join `gost` `g` on(`r`.`gost_id` = `g`.`gost_id`)) join `soba` `s` on(`r`.`soba_id` = `s`.`soba_id`)) ;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `gost`
--
ALTER TABLE `gost`
  ADD PRIMARY KEY (`gost_id`);

--
-- Indexes for table `korisnik`
--
ALTER TABLE `korisnik`
  ADD PRIMARY KEY (`korisnik_id`),
  ADD UNIQUE KEY `korisnicko_ime` (`korisnicko_ime`);

--
-- Indexes for table `placanje`
--
ALTER TABLE `placanje`
  ADD PRIMARY KEY (`placanje_id`),
  ADD KEY `fk_placanje_rezervacija_idx` (`rezervacija_id`);

--
-- Indexes for table `recenzija`
--
ALTER TABLE `recenzija`
  ADD PRIMARY KEY (`recenzija_id`),
  ADD KEY `fk_rec_gost_idx` (`gost_id`),
  ADD KEY `fk_rec_rez_idx` (`rezervacija_id`);

--
-- Indexes for table `rezervacija`
--
ALTER TABLE `rezervacija`
  ADD PRIMARY KEY (`rezervacija_id`),
  ADD KEY `fk_rezervacija_gost_idx` (`gost_id`),
  ADD KEY `fk_rezervacija_soba_idx` (`soba_id`);

--
-- Indexes for table `soba`
--
ALTER TABLE `soba`
  ADD PRIMARY KEY (`soba_id`),
  ADD UNIQUE KEY `uq_soba_broj_sobe` (`broj_sobe`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `gost`
--
ALTER TABLE `gost`
  MODIFY `gost_id` int(11) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=15;

--
-- AUTO_INCREMENT for table `korisnik`
--
ALTER TABLE `korisnik`
  MODIFY `korisnik_id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=22;

--
-- AUTO_INCREMENT for table `placanje`
--
ALTER TABLE `placanje`
  MODIFY `placanje_id` int(11) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT for table `recenzija`
--
ALTER TABLE `recenzija`
  MODIFY `recenzija_id` int(11) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `rezervacija`
--
ALTER TABLE `rezervacija`
  MODIFY `rezervacija_id` int(11) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT for table `soba`
--
ALTER TABLE `soba`
  MODIFY `soba_id` int(11) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=14;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `placanje`
--
ALTER TABLE `placanje`
  ADD CONSTRAINT `fk_placanje_rezervacija` FOREIGN KEY (`rezervacija_id`) REFERENCES `rezervacija` (`rezervacija_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `recenzija`
--
ALTER TABLE `recenzija`
  ADD CONSTRAINT `fk_rec_gost` FOREIGN KEY (`gost_id`) REFERENCES `gost` (`gost_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rec_rez` FOREIGN KEY (`rezervacija_id`) REFERENCES `rezervacija` (`rezervacija_id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Constraints for table `rezervacija`
--
ALTER TABLE `rezervacija`
  ADD CONSTRAINT `fk_rezervacija_gost` FOREIGN KEY (`gost_id`) REFERENCES `gost` (`gost_id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rezervacija_soba` FOREIGN KEY (`soba_id`) REFERENCES `soba` (`soba_id`) ON DELETE CASCADE ON UPDATE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;

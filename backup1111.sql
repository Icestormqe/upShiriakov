-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: localhost    Database: cursach1
-- ------------------------------------------------------
-- Server version	9.4.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `cursach1`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `cursach1` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;

USE `cursach1`;

--
-- Table structure for table `category`
--

DROP TABLE IF EXISTS `category`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `category` (
  `id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(255) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `category`
--

LOCK TABLES `category` WRITE;
/*!40000 ALTER TABLE `category` DISABLE KEYS */;
INSERT INTO `category` VALUES (1,'Протеины (Сывороточные)'),(2,'Протеины (Казеиновые)'),(3,'Протеины (Изоляты)'),(4,'Протеины (Гидролизаты)'),(5,'Протеины (Растительные)'),(6,'Гейнеры (Высокоуглеводные)'),(7,'Гейнеры (Высокобелковые)'),(8,'Аминокислоты (Комплексные)'),(9,'BCAA (Аминокислоты)'),(10,'Креатин Моногидрат'),(11,'Креатин с транспортной системой'),(12,'L-Карнитин (Жиросжигатели)'),(13,'Термогенные жиросжигатели'),(14,'Липотропные жиросжигатели'),(15,'Блокаторы кортизола'),(16,'Предтренировочные комплексы'),(17,'Послетренировочные комплексы'),(18,'Изотоники и гипотоники'),(19,'Энергетические гели'),(20,'Спортивные батончики (Белковые)'),(21,'Спортивные батончики (Мюсли)'),(22,'Протеиновое печенье'),(23,'Низкокалорийные джемы и соусы'),(24,'Арахисовая паста'),(25,'Витаминно-минеральные комплексы'),(26,'Витамины группы B'),(27,'Витамин C для спортсменов'),(28,'Витамин D3 и цинк'),(29,'Омега-3 и жирные кислоты'),(30,'Хондропротекторы (Для суставов и связок)'),(31,'Коллаген гидролизованный'),(32,'Глюкозамин и Хондроитин'),(33,'MSM (Метилсульфонилметан)'),(34,'Тестобустеры (Трибулус)'),(35,'ZMA комплексы'),(36,'D-Аспарагиновая кислота'),(37,'Экстракт левзеи (Экдистерон)'),(38,'Глютамин'),(39,'Аргинин и донаторы азота'),(40,'Цитруллин Малат'),(41,'Бета-Аланин'),(42,'Таурин'),(43,'Гайд-добавки (Адаптогены)'),(44,'Экстракт Гуараны'),(45,'Кофеин в капсулах'),(46,'Пробиотики для спортсменов'),(47,'Иммуномодуляторы'),(48,'Снотворные и релаксанты (GABA)'),(49,'Мелатонин'),(50,'Заменители питания');
/*!40000 ALTER TABLE `category` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `clients`
--

DROP TABLE IF EXISTS `clients`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `clients` (
  `id_client` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(255) NOT NULL,
  `phone_number` varchar(50) NOT NULL,
  PRIMARY KEY (`id_client`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clients`
--

LOCK TABLES `clients` WRITE;
/*!40000 ALTER TABLE `clients` DISABLE KEYS */;
INSERT INTO `clients` VALUES (1,'Александр Иванов','+7-965-831-1103'),(2,'Мария Сидорова','+7-965-831-1104'),(3,'Владимир Попов','+7-965-831-1105'),(4,'Анастасия Кузнецова','+7-965-831-1106'),(5,'Роман Васильев','+7-965-831-1107'),(6,'Светлана Морозова','+7-965-831-1108'),(7,'Артём Фёдоров','+7-965-831-1109'),(8,'Виктория Соколова','+7-965-831-1110'),(9,'Кирилл Николаев','+7-965-831-1111'),(10,'Полина Егорова','+7-965-831-1112'),(11,'Илья Новиков','+7-965-831-1113'),(12,'Ксения Павлова','+7-965-831-1114'),(13,'Егор Морозов','+7-965-831-1115'),(14,'Екатерина Соловьева','+7-965-831-1116'),(15,'Никита Соловьев','+7-965-831-1117'),(16,'Наталья Романова','+7-965-831-1118'),(17,'Иван Васильев','+7-965-831-1119'),(18,'Дарья Зайцева','+7-965-831-1120'),(19,'Михаил Зайцев','+7-965-831-1121'),(20,'Елена Петрова','+7-965-831-1122'),(21,'Дмитрий Петров','+7-965-831-1123'),(22,'Ольга Смирнова','+7-965-831-1124'),(23,'Максим Смирнов','+7-965-831-1125'),(24,'Анна Волкова','+7-965-831-1126'),(25,'Сергей Волков','+7-965-831-1127'),(26,'Татьяна Лебедева','+7-965-831-1128'),(27,'Андрей Лебедев','+7-965-831-1129'),(28,'Юлия Козлова','+7-965-831-1130'),(29,'Алексей Козлов','+7-965-831-1131'),(30,'Ирина Новикова','+7-965-831-1132'),(31,'Илья Новиков','+7-965-831-1133'),(32,'Ксения Павлова','+7-965-831-1134'),(33,'Егор Морозов','+7-965-831-1135'),(34,'Екатерина Соловьева','+7-965-831-1136'),(35,'Никита Соловьев','+7-965-831-1137'),(36,'Наталья Романова','+7-965-831-1138'),(37,'Иван Васильев','+7-965-831-1139'),(38,'Дарья Зайцева','+7-965-831-1140'),(39,'Михаил Зайцев','+7-965-831-1141'),(40,'Елена Петрова','+7-965-831-1142'),(41,'Дмитрий Петров','+7-965-831-1143'),(42,'Ольга Смирнова','+7-965-831-1144'),(43,'Максим Смирнов','+7-965-831-1145'),(44,'Анна Волкова','+7-965-831-1146'),(45,'Сергей Волков','+7-965-831-1147'),(46,'Татьяна Лебедева','+7-965-831-1148'),(47,'Андрей Лебедев','+7-965-831-1149'),(48,'Юлия Козлова','+7-965-831-1150'),(49,'Алексей Козлов','+7-965-831-1151'),(50,'Ирина Новикова','+7-965-831-1152');
/*!40000 ALTER TABLE `clients` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ordercomposition`
--

DROP TABLE IF EXISTS `ordercomposition`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `ordercomposition` (
  `id_composition` int NOT NULL AUTO_INCREMENT,
  `id_order` int NOT NULL,
  `id_product` int NOT NULL,
  `quantity` int NOT NULL,
  `cost` decimal(10,2) NOT NULL,
  PRIMARY KEY (`id_composition`),
  KEY `id_order` (`id_order`),
  KEY `id_product` (`id_product`),
  CONSTRAINT `ordercomposition_ibfk_1` FOREIGN KEY (`id_order`) REFERENCES `orders` (`id_order`),
  CONSTRAINT `ordercomposition_ibfk_2` FOREIGN KEY (`id_product`) REFERENCES `products` (`id_product`)
) ENGINE=InnoDB AUTO_INCREMENT=72 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ordercomposition`
--

LOCK TABLES `ordercomposition` WRITE;
/*!40000 ALTER TABLE `ordercomposition` DISABLE KEYS */;
INSERT INTO `ordercomposition` VALUES (1,41,8,1,3414.51),(2,16,15,2,6786.36),(3,44,48,1,2780.07),(4,3,2,1,1218.28),(5,33,39,1,2657.23),(6,46,42,4,4903.40),(7,38,18,1,3486.99),(8,12,45,4,6916.20),(9,10,14,3,2187.84),(10,25,7,3,11578.44),(11,39,17,1,3364.87),(12,35,8,4,2523.84),(13,19,41,3,8174.64),(14,46,5,1,3077.31),(15,50,19,1,3892.33),(16,7,25,3,6612.96),(17,24,11,3,5376.42),(18,43,18,1,2858.35),(19,11,35,2,1972.58),(20,25,18,2,6350.76),(21,50,50,1,1262.00),(22,3,21,4,5698.04),(23,14,37,3,3579.09),(24,32,26,4,3600.24),(25,9,16,3,10312.38),(26,28,38,4,7281.56),(27,9,33,4,2727.28),(28,4,8,2,5870.54),(29,44,28,1,1916.02),(30,39,30,3,13135.59),(31,1,44,1,3163.18),(32,35,49,3,10584.33),(33,22,8,3,6378.03),(34,30,1,3,13145.79),(35,49,12,1,3956.18),(36,20,41,2,1883.84),(37,49,11,1,2815.57),(38,32,2,1,4202.21),(39,20,16,1,1311.66),(40,37,6,1,3374.01),(41,5,49,2,1678.48),(42,31,36,2,2826.48),(43,39,28,2,8402.88),(44,49,47,2,6588.78),(45,26,43,3,6420.06),(46,34,29,1,1341.20),(47,5,22,1,2770.90),(48,15,38,2,660.40),(49,46,41,1,1261.56),(50,3,22,1,2459.46),(51,2,3,1,16634.71),(52,6,7,1,3962.11),(53,8,9,1,7410.34),(54,13,14,1,9044.00),(55,17,18,1,4999.34),(56,18,19,1,5162.53),(57,21,22,1,5782.43),(58,23,24,1,4994.25),(59,27,28,1,1398.62),(60,29,30,1,8721.44),(61,36,37,1,11015.28),(62,40,41,1,13134.71),(63,42,43,1,5488.77),(64,45,46,1,2425.83),(65,47,48,1,5403.85),(66,48,49,1,2876.90),(67,61,12,1,15215.47),(68,62,13,1,453698.26),(69,67,5,6,2817.68),(70,68,6,2,1310.72),(71,69,4,4,3282.74);
/*!40000 ALTER TABLE `ordercomposition` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `id_order` int NOT NULL AUTO_INCREMENT,
  `order_date` date NOT NULL,
  `id_client` int NOT NULL,
  `id_user` int NOT NULL,
  `id_status` int NOT NULL,
  `total_cost` decimal(10,2) NOT NULL,
  PRIMARY KEY (`id_order`),
  KEY `id_client` (`id_client`),
  KEY `id_user` (`id_user`),
  KEY `id_status` (`id_status`),
  CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`id_client`) REFERENCES `clients` (`id_client`),
  CONSTRAINT `orders_ibfk_2` FOREIGN KEY (`id_user`) REFERENCES `users` (`id_user`),
  CONSTRAINT `orders_ibfk_3` FOREIGN KEY (`id_status`) REFERENCES `orderstatuses` (`id_status`)
) ENGINE=InnoDB AUTO_INCREMENT=70 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
INSERT INTO `orders` VALUES (1,'2026-06-13',4,2,1,3163.18),(2,'2026-02-05',24,7,2,16634.71),(3,'2026-01-23',19,28,1,9375.78),(4,'2026-03-01',17,39,1,5870.54),(5,'2026-06-16',23,35,2,4449.38),(6,'2026-03-13',26,1,2,3962.11),(7,'2026-04-19',11,18,2,6612.96),(8,'2026-03-28',4,6,1,7410.34),(9,'2026-03-30',20,17,2,13039.66),(10,'2026-05-18',4,25,1,2187.84),(11,'2026-06-10',20,24,2,1972.58),(12,'2026-01-12',22,15,2,6916.20),(13,'2026-08-07',8,7,2,9044.00),(14,'2026-08-02',12,11,1,3579.09),(15,'2026-03-10',23,44,2,660.40),(16,'2026-02-13',18,47,2,6786.36),(17,'2026-03-11',30,41,2,4999.34),(18,'2026-03-25',27,50,2,5162.53),(19,'2026-01-09',26,21,2,8174.64),(20,'2026-08-22',19,46,1,3195.50),(21,'2026-04-12',29,42,2,5782.43),(22,'2026-03-05',24,36,2,6378.03),(23,'2026-04-20',29,38,1,4994.25),(24,'2026-02-05',17,32,1,5376.42),(25,'2026-01-29',5,41,2,17929.20),(26,'2026-06-02',3,25,1,6420.06),(27,'2026-05-16',9,36,2,1398.62),(28,'2026-07-04',4,44,2,7281.56),(29,'2026-07-16',21,22,2,8721.44),(30,'2026-04-27',1,47,1,13145.79),(31,'2026-05-09',25,12,1,2826.48),(32,'2026-06-10',10,41,1,7802.45),(33,'2026-04-06',25,11,1,2657.23),(34,'2026-05-16',30,1,2,1341.20),(35,'2026-01-29',30,24,2,13108.17),(36,'2026-03-20',8,4,2,11015.28),(37,'2026-01-21',3,47,2,3374.01),(38,'2026-07-14',18,50,2,3486.99),(39,'2026-08-31',18,11,2,24903.34),(40,'2026-04-19',7,35,2,13134.71),(41,'2026-07-02',10,26,1,3414.51),(42,'2026-04-23',29,34,2,5488.77),(43,'2026-01-17',11,2,2,2858.35),(44,'2026-02-26',1,5,2,4696.09),(45,'2026-01-18',29,3,2,2425.83),(46,'2026-03-02',9,43,2,9242.27),(47,'2026-07-05',30,37,2,5403.85),(48,'2026-05-02',26,27,2,2876.90),(49,'2026-04-21',12,28,2,13360.53),(50,'2026-01-14',22,42,1,5154.33),(61,'2026-12-09',5,16,2,15215.47),(62,'2026-12-10',11,16,3,453698.26),(63,'2026-12-10',5,16,3,76130.00),(64,'2026-12-10',4,16,3,78811.92),(65,'2026-12-10',9,16,3,59813.68),(66,'2026-12-10',9,16,3,11270.72),(67,'2026-12-10',8,16,3,15215.47),(68,'2026-12-10',10,16,3,2621.44),(69,'2026-12-10',10,16,3,13130.96);
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `orderstatuses`
--

DROP TABLE IF EXISTS `orderstatuses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orderstatuses` (
  `id_status` int NOT NULL AUTO_INCREMENT,
  `status` varchar(255) NOT NULL,
  PRIMARY KEY (`id_status`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orderstatuses`
--

LOCK TABLES `orderstatuses` WRITE;
/*!40000 ALTER TABLE `orderstatuses` DISABLE KEYS */;
INSERT INTO `orderstatuses` VALUES (1,'Отмена'),(2,'Выполнен'),(3,'В процессе');
/*!40000 ALTER TABLE `orderstatuses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `id_product` int NOT NULL AUTO_INCREMENT,
  `id_category` int NOT NULL,
  `name` varchar(255) NOT NULL,
  `description` text,
  `quantity` int NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `gram` varchar(45) NOT NULL,
  `article` varchar(45) NOT NULL,
  `fotos` varchar(100) NOT NULL,
  PRIMARY KEY (`id_product`),
  KEY `id_category` (`id_category`),
  CONSTRAINT `products_ibfk_1` FOREIGN KEY (`id_category`) REFERENCES `category` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,1,'Whey Protein 100%','Сывороточный протеин высокой степени очистки для роста мышц',103,3494.85,'900','SP1001','prod_20261211082130281'),(2,2,'Casein Protein Night','Медленный казеиновый протеин для ночного восстановления',0,3648.70,'300','SP1002','2'),(3,9,'BCAA 2:1:1 Powder','Комплекс незаменимых аминокислот против катаболизма',59,4991.18,'900','SP1003','3'),(4,10,'Creatine Monohydrate Pure','Чистый креатин моногидрат для увеличения силы и выносливости',73,3282.74,'300','SP1004','4'),(5,6,'Mass Gainer Premium','Высокоуглеводный гейнер для быстрого набора массы',58,2817.68,'900','SP1005','5'),(6,12,'L-Carnitine 3000 Liquid','Жидкий Л-карнитин для эффективного жиросжигания',68,1310.72,'500','SP1006','6'),(7,16,'Pre-Workout Energy Blast','Мощный предтренировочный комплекс с кофеином и бета-аланином',16,2393.12,'120','SP1007','7'),(8,29,'Omega-3 Fish Oil Ultra','Высококонцентрированные жирные кислоты для сердца и суставов',68,4432.48,'120','SP1008','8'),(9,30,'Joint Support Glucosamine','Комплекс для защиты и восстановления суставов и связок',62,2105.29,'120','SP1009','9'),(10,31,'Collagen Peptides Hydrolyzed','Гидролизованный коллаген для здоровья кожи. волос и суставов',57,404.25,'120','SP1010','10'),(11,18,'Isotonic Hydration Drink','Изотонический напиток для восстановления электролитного баланса',14,3023.56,'500','SP1011','11'),(12,19,'Energy Gel Fast Carb','Быстрые углеводы в виде геля для циклических видов спорта',60,4572.62,'40','SP1012','12'),(13,20,'Protein Bar High Protein','Протеиновый батончик с минимальным содержанием сахара',115,2789.91,'900','SP1013','13'),(14,35,'ZMA Anabolic Support','Комплекс цинка. магния и витамина B6 для глубокого сна',106,665.89,'120','SP1014','14'),(15,40,'Citrulline Malate Pump','Цитруллин малат для мощного пампинга и выносливости',72,4137.50,'300','SP1015','15'),(16,41,'Beta-Alanine Endurance','Бета-аланин для снижения закисления мышц',40,3179.86,'300','SP1016','16'),(17,38,'Glutamine Recovery','Аминокислота глютамин для поддержки иммунитета и восстановления',16,5480.17,'300','SP1017','17'),(18,34,'Testo Booster Tribulus','Натуральный бустер тестостерона на основе трибулуса',35,1408.97,'120','SP1018','18'),(19,25,'Multivitamin Daily Sport','Комплекс витаминов и минералов для людей с высокой активностью',50,610.46,'120','SP1019','19'),(20,28,'Vitamin D3 5000 IU','Витамин Д3 для укрепления иммунитета и костей',74,5232.55,'120','SP1020','20'),(21,27,'Vitamin C 1000mg Immunity','Высокая дозировка витамина C для антиоксидантной защиты',69,1918.98,'120','SP1021','21'),(22,5,'Soy Protein Isolated','Изолят соевого белка для вегетарианцев',29,2072.51,'900','SP1022','22'),(23,4,'Beef Protein Hydrolyzed','Гидролизат говяжьего протеина без лактозы',88,2311.99,'900','SP1023','23'),(24,13,'Thermo Fat Burner Extreme','Термогенный жиросжигатель для ускорения метаболизма',79,3811.48,'120','SP1024','24'),(25,14,'Lipo Lean Capsules','Липотропный жиросжигатель без стимуляторов ЦНС',105,577.01,'120','SP1025','25'),(26,44,'Guarana Energy Shot','Экстракт гуараны в ампулах для мгновенного тонуса',72,2772.78,'500','SP1026','26'),(27,45,'Caffeine Anhydrous','Безводный кофеин в капсулах для концентрации',93,5215.53,'120','SP1027','27'),(28,48,'GABA Calm & Sleep','Гамма-аминомасляная кислота для улучшения качества сна',45,3184.71,'120','SP1028','28'),(29,49,'Melatonin 5mg','Мелатонин для быстрой адаптации к сну',98,3191.60,'120','SP1029','29'),(30,24,'Peanut Butter Creamy','Натуральная арахисовая паста без добавления сахара и масел',13,839.14,'500','SP1030','30'),(31,22,'Protein Cookies Low Carb','Низкоуглеводное протеиновое печенье',55,4316.68,'900','SP1031','31'),(32,23,'Zero Calorie Sweetener','Низкокалорийный сироп для диетических десертов',69,3021.11,'120','SP1032','32'),(33,8,'EAA Essential Amino Acids','Полный комплекс незаменимых аминокислот',9,969.64,'300','SP1033','33'),(34,39,'Arginine AKG Nitro','Аргинин для улучшения кровообращения и питания мышц',72,3276.61,'120','SP1034','34'),(35,42,'Taurine Energy','Таурин в порошке для поддержки энергообмена',39,2767.65,'120','SP1035','35'),(36,46,'Probiotic Sport Balance','Пробиотики для нормализации пищеварения спортсменов',20,3666.34,'120','SP1036','36'),(37,25,'Coenzyme Q10 100mg','Коэнзим Q10 для здоровья сердца и выработки энергии',70,4747.42,'120','SP1037','37'),(38,25,'Magnesium Chelate','Хелат магния против судорог и стресса',59,3010.42,'120','SP1038','38'),(39,28,'Zinc Picolinate','Пиколинат цинка для поддержания уровня тестостерона',20,1128.01,'120','SP1039','39'),(40,26,'B-Complex Active','Полный набор витаминов группы B для нервной системы',38,5268.53,'120','SP1040','40'),(41,3,'Whey Isolate Platinum','Изолят сывороточного белка с нулевым содержанием углеводов',97,2327.51,'120','SP1041','41'),(42,2,'Micellar Casein Premium','Мицеллярный казеин длительного действия',44,1879.97,'120','SP1042','42'),(43,6,'Carbo Loader Powder','Углеводная смесь для загрузки перед соревнованиями',65,1725.57,'300','SP1043','43'),(44,5,'Egg Protein Pure','Чистый яичный альбумин с высокой биодоступностью',91,4478.48,'900','SP1044','44'),(45,8,'HMB Anti-Catabolic','Гидроксиметилбутират для защиты мышц при сушке',33,926.59,'120','SP1045','45'),(46,39,'AAKG Pump Booster','Альфа-кетоглутарат аргинина в капсулах',11,3382.74,'120','SP1046','46'),(47,32,'Chondroitin & Glucosamine MSM','Тройной комплекс для здоровья опорно-двигательного аппарата',26,1173.50,'120','SP1047','47'),(48,8,'Liquid Amino Shot','Жидкие аминокислоты мгновенного усвоения',49,747.70,'300','SP1048','48'),(49,50,'Protein Pancake Mix','Смесь для приготовления высокобелковых блинчиков',53,5254.66,'900','SP1049','49'),(50,13,'Green Tea Extract Slim','Экстракт зеленого чая для контроля веса',100,3791.02,'120','SP1050','50');
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `id_role` int NOT NULL AUTO_INCREMENT,
  `role` varchar(255) NOT NULL,
  PRIMARY KEY (`id_role`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'Администратор'),(2,'Товаровед'),(3,'Продавец');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `id_user` int NOT NULL AUTO_INCREMENT,
  `full_name` varchar(255) NOT NULL,
  `login` varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `id_role` int NOT NULL,
  PRIMARY KEY (`id_user`),
  UNIQUE KEY `login` (`login`),
  KEY `id_role` (`id_role`),
  CONSTRAINT `users_ibfk_1` FOREIGN KEY (`id_role`) REFERENCES `roles` (`id_role`)
) ENGINE=InnoDB AUTO_INCREMENT=52 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Кузнецов Александр','admin','admin',1),(2,'Новикова Ольга','olga_novikova','pass_2424',1),(3,'Иванов Александр','tovar','tovar',2),(4,'Федорова Юлия','yuliya_fedorova','pass_1434',2),(5,'Васильев Михаил','mikhail_vasilev','pass_4611',2),(6,'Иванова Анна','anna_ivanova','pass_3615',2),(7,'Кузнецов Максим','maksim_kuznetsov','pass_3547',2),(8,'Петрова Мария','mariya_petrova','pass_2519',2),(9,'Попова Мария','mariya_popova','pass_5333',2),(10,'Новиков Евгений','evgeniy_novikov','pass_3045',2),(11,'Петров Иван','ivan_petrov','pass_5803',2),(12,'Попов Артем','artem_popov','pass_4150',2),(13,'Сергеев Александр','aleksandr_sergeev','pass_5741',2),(14,'Петров Алексей','aleksey_petrov','pass_7227',2),(15,'Смирнова Мария','mariya_smirnova','pass_7065',2),(16,'Петрова Анна','prod','prod',3),(17,'Смирнов Алексей','aleksey_smirnov','pass_8573',3),(18,'Сергеева Юлия','yuliya_sergeeva','pass_6313',3),(19,'Сергеев Александр','aleksandr_sergeev1','pass_1525',3),(20,'Кузнецов Иван','ivan_kuznetsov','pass_2084',3),(21,'Попова Ирина','irina_popova','pass_4483',3),(22,'Соколов Иван','ivan_sokolov','pass_3340',3),(23,'Новикова Екатерина','ekaterina_novikova','pass_9830',3),(24,'Васильева Ирина','irina_vasileva','pass_7543',3),(25,'Новикова Наталья','natalya_novikova','pass_9085',3),(26,'Петрова Елена','elena_petrova','pass_3504',3),(27,'Федоров Иван','ivan_fedorov','pass_2040',3),(28,'Соколова Ирина','irina_sokolova','pass_9669',3),(29,'Иванова Юлия','yuliya_ivanova','pass_2876',3),(30,'Кузнецов Михаил','mikhail_kuznetsov','pass_6573',3),(31,'Смирнова Татьяна','tatyana_smirnova','pass_8433',3),(32,'Новикова Анна','anna_novikova','pass_3927',3),(33,'Кузнецов Сергей','sergey_kuznetsov','pass_9317',3),(34,'Попов Дмитрий','dmitriy_popov','pass_3646',3),(35,'Иванов Михаил','mikhail_ivanov','pass_6310',3),(36,'Попова Ольга','olga_popova','pass_6038',3),(37,'Федорова Екатерина','ekaterina_fedorova','pass_2290',3),(38,'Петрова Светлана','svetlana_petrova','pass_9727',3),(39,'Соколов Дмитрий','dmitriy_sokolov','pass_3705',3),(40,'Васильева Ирина','irina_vasileva1','pass_4470',3),(41,'Кузнецов Алексей','aleksey_kuznetsov','pass_7537',3),(42,'Соколов Максим','maksim_sokolov','pass_9479',3),(43,'Сергеева Екатерина','ekaterina_sergeeva','pass_2049',3),(44,'Новикова Ирина','irina_novikova','pass_4770',3),(45,'Петров Александр','aleksandr_petrov','pass_1964',3),(46,'Попова Елена','elena_popova','pass_2160',3),(47,'Соколов Андрей','andrey_sokolov','pass_4510',3),(48,'Федоров Артем','artem_fedorov','pass_8744',3),(49,'Васильева Светлана','svetlana_vasileva','pass_4119',3),(50,'Попова Татьяна','tatyana_popova','pass_7939',3),(51,'Мысягина Мария Игоревна','mashka','123',1);
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'cursach1'
--

--
-- Dumping routines for database 'cursach1'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-11  9:04:15

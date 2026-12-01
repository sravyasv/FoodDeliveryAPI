CREATE DATABASE  IF NOT EXISTS `fooddeliverydb` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci */ /*!80016 DEFAULT ENCRYPTION='N' */;
USE `fooddeliverydb`;
-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: localhost    Database: fooddeliverydb
-- ------------------------------------------------------
-- Server version	8.4.6

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `admin`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `admin` (
  `AdminId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `ContactNumber` varchar(15) NOT NULL,
  PRIMARY KEY (`AdminId`),
  UNIQUE KEY `UserId` (`UserId`),
  UNIQUE KEY `ContactNumber` (`ContactNumber`),
  CONSTRAINT `fk_admin_user` FOREIGN KEY (`UserId`) REFERENCES `user` (`UserId`) ON DELETE CASCADE,
  CONSTRAINT `chk_admin_contact` CHECK (regexp_like(`ContactNumber`,_utf8mb4'^[6-9][0-9]{9}$'))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `auditlog`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `auditlog` (
  `AuditLogId` int NOT NULL AUTO_INCREMENT,
  `UserId` int DEFAULT NULL,
  `Action` varchar(100) NOT NULL,
  `EntityType` varchar(50) NOT NULL,
  `EntityId` int DEFAULT NULL,
  `Description` varchar(500) DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`AuditLogId`),
  KEY `UserId` (`UserId`),
  CONSTRAINT `auditlog_ibfk_1` FOREIGN KEY (`UserId`) REFERENCES `user` (`UserId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `cart`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cart` (
  `CartId` int NOT NULL AUTO_INCREMENT,
  `CustomerId` int NOT NULL,
  `RestaurantId` int NOT NULL,
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`CartId`),
  UNIQUE KEY `uq_customer_cart` (`CustomerId`),
  KEY `fk_cart_restaurant` (`RestaurantId`),
  CONSTRAINT `fk_cart_customer` FOREIGN KEY (`CustomerId`) REFERENCES `customer` (`CustomerId`) ON DELETE CASCADE,
  CONSTRAINT `fk_cart_restaurant` FOREIGN KEY (`RestaurantId`) REFERENCES `restaurant` (`RestaurantId`) ON DELETE CASCADE
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `cartitem`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cartitem` (
  `CartItemId` int NOT NULL AUTO_INCREMENT,
  `CartId` int NOT NULL,
  `MenuItemId` int NOT NULL,
  `Quantity` int NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `TotalPrice` decimal(10,2) NOT NULL,
  PRIMARY KEY (`CartItemId`),
  UNIQUE KEY `uq_cart_menuitem` (`CartId`,`MenuItemId`),
  KEY `fk_cartitem_menu` (`MenuItemId`),
  CONSTRAINT `fk_cartitem_cart` FOREIGN KEY (`CartId`) REFERENCES `cart` (`CartId`) ON DELETE CASCADE,
  CONSTRAINT `fk_cartitem_menu` FOREIGN KEY (`MenuItemId`) REFERENCES `menuitem` (`MenuItemId`) ON DELETE CASCADE,
  CONSTRAINT `chk_quantity` CHECK ((`Quantity` > 0)),
  CONSTRAINT `chk_totalprice` CHECK ((`TotalPrice` >= 0)),
  CONSTRAINT `chk_unitprice` CHECK ((`UnitPrice` >= 0))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `checkout`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `checkout` (
  `CheckoutId` int NOT NULL AUTO_INCREMENT,
  `CustomerId` int NOT NULL,
  `RestaurantId` int NOT NULL,
  `DeliveryAddress` varchar(255) NOT NULL,
  `Latitude` decimal(10,8) NOT NULL,
  `Longitude` decimal(11,8) NOT NULL,
  `CouponId` int DEFAULT NULL,
  `TipAmount` decimal(10,2) NOT NULL DEFAULT '0.00',
  `Subtotal` decimal(10,2) NOT NULL,
  `DiscountAmount` decimal(10,2) NOT NULL,
  `DeliveryFee` decimal(10,2) NOT NULL,
  `PlatformFee` decimal(10,2) NOT NULL,
  `TotalAmount` decimal(10,2) NOT NULL,
  `EstimatedDeliveryTime` datetime NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`CheckoutId`),
  UNIQUE KEY `CustomerId` (`CustomerId`),
  KEY `fk_checkout_restaurant` (`RestaurantId`),
  KEY `fk_checkout_coupon` (`CouponId`),
  CONSTRAINT `fk_checkout_coupon` FOREIGN KEY (`CouponId`) REFERENCES `coupon` (`CouponId`),
  CONSTRAINT `fk_checkout_customer` FOREIGN KEY (`CustomerId`) REFERENCES `customer` (`CustomerId`) ON DELETE CASCADE,
  CONSTRAINT `fk_checkout_restaurant` FOREIGN KEY (`RestaurantId`) REFERENCES `restaurant` (`RestaurantId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `coupon`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `coupon` (
  `CouponId` int NOT NULL AUTO_INCREMENT,
  `CouponCode` varchar(30) NOT NULL,
  `DiscountType` enum('Flat','Percentage') NOT NULL,
  `DiscountValue` decimal(10,2) NOT NULL,
  `MinimumOrderAmount` decimal(10,2) DEFAULT '0.00',
  `MaximumDiscount` decimal(10,2) DEFAULT NULL,
  `StartDate` date NOT NULL,
  `ExpiryDate` date NOT NULL,
  `IsActive` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`CouponId`),
  UNIQUE KEY `CouponCode` (`CouponCode`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `cuisine`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `cuisine` (
  `CuisineId` int NOT NULL AUTO_INCREMENT,
  `RestaurantId` int NOT NULL,
  `CuisineName` varchar(50) NOT NULL,
  PRIMARY KEY (`CuisineId`),
  KEY `fk_cuisine_restaurant` (`RestaurantId`),
  CONSTRAINT `fk_cuisine_restaurant` FOREIGN KEY (`RestaurantId`) REFERENCES `restaurant` (`RestaurantId`) ON DELETE CASCADE
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `customer`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `customer` (
  `CustomerId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `ContactNumber` varchar(15) NOT NULL,
  `HouseNo` varchar(50) DEFAULT NULL,
  `Street` varchar(100) DEFAULT NULL,
  `Area` varchar(100) DEFAULT NULL,
  `City` varchar(50) DEFAULT NULL,
  `State` varchar(50) DEFAULT NULL,
  `Pincode` varchar(10) DEFAULT NULL,
  `Latitude` decimal(10,8) DEFAULT NULL,
  `Longitude` decimal(11,8) DEFAULT NULL,
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`CustomerId`),
  UNIQUE KEY `UserId` (`UserId`),
  UNIQUE KEY `ContactNumber` (`ContactNumber`),
  CONSTRAINT `fk_customer_user` FOREIGN KEY (`UserId`) REFERENCES `user` (`UserId`) ON DELETE CASCADE,
  CONSTRAINT `chk_customer_contact` CHECK (regexp_like(`ContactNumber`,_utf8mb4'^[6-9][0-9]{9}$')),
  CONSTRAINT `chk_customer_pincode` CHECK ((regexp_like(`Pincode`,_utf8mb4'^[0-9]{6}$') or (`Pincode` is null)))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `deliveryassignment`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `deliveryassignment` (
  `AssignmentId` int NOT NULL AUTO_INCREMENT,
  `OrderId` int NOT NULL,
  `DeliveryPartnerId` int NOT NULL,
  `AssignmentStatus` enum('Assigned','Accepted','Rejected','CancelledByPartner','Expired') NOT NULL,
  `AssignedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  `RespondedAt` datetime DEFAULT NULL,
  `CancellationReason` varchar(255) DEFAULT NULL,
  `CancelledBy` varchar(50) DEFAULT NULL,
  `CancelledAt` datetime DEFAULT NULL,
  `ResponseDeadline` datetime DEFAULT NULL,
  PRIMARY KEY (`AssignmentId`),
  KEY `fk_assignment_order` (`OrderId`),
  KEY `fk_assignment_partner` (`DeliveryPartnerId`),
  CONSTRAINT `fk_assignment_order` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`) ON DELETE CASCADE,
  CONSTRAINT `fk_assignment_partner` FOREIGN KEY (`DeliveryPartnerId`) REFERENCES `deliverypartner` (`DeliveryPartnerId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `deliverypartner`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `deliverypartner` (
  `DeliveryPartnerId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `ContactNumber` varchar(15) NOT NULL,
  `Area` varchar(100) NOT NULL,
  `City` varchar(50) NOT NULL,
  `Pincode` varchar(10) NOT NULL,
  `Latitude` decimal(10,8) NOT NULL,
  `Longitude` decimal(11,8) NOT NULL,
  `VehicleType` varchar(30) NOT NULL,
  `VehicleNumber` varchar(20) NOT NULL,
  `AvailabilityStatus` enum('Available','Busy','Offline') DEFAULT 'Offline',
  `ApprovalStatus` enum('Pending','Approved','Rejected','Suspended') DEFAULT 'Pending',
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  `DeliveryPartnerRating` decimal(3,2) DEFAULT '0.00',
  `TotalRatings` int DEFAULT '0',
  PRIMARY KEY (`DeliveryPartnerId`),
  UNIQUE KEY `UserId` (`UserId`),
  UNIQUE KEY `ContactNumber` (`ContactNumber`),
  UNIQUE KEY `VehicleNumber` (`VehicleNumber`),
  CONSTRAINT `fk_partner_user` FOREIGN KEY (`UserId`) REFERENCES `user` (`UserId`) ON DELETE CASCADE,
  CONSTRAINT `chk_partner_contact` CHECK (regexp_like(`ContactNumber`,_utf8mb4'^[6-9][0-9]{9}$')),
  CONSTRAINT `chk_partner_pincode` CHECK (regexp_like(`Pincode`,_utf8mb4'^[0-9]{6}$'))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `feedback`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `feedback` (
  `FeedbackId` int NOT NULL AUTO_INCREMENT,
  `OrderId` int NOT NULL,
  `CustomerId` int NOT NULL,
  `RestaurantId` int NOT NULL,
  `DeliveryPartnerId` int NOT NULL,
  `RestaurantRating` int NOT NULL,
  `DeliveryRating` int NOT NULL,
  `Review` text,
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`FeedbackId`),
  KEY `fk_feedback_order` (`OrderId`),
  KEY `fk_feedback_customer` (`CustomerId`),
  KEY `fk_feedback_restaurant` (`RestaurantId`),
  KEY `fk_feedback_deliverypartner` (`DeliveryPartnerId`),
  CONSTRAINT `fk_feedback_customer` FOREIGN KEY (`CustomerId`) REFERENCES `customer` (`CustomerId`),
  CONSTRAINT `fk_feedback_deliverypartner` FOREIGN KEY (`DeliveryPartnerId`) REFERENCES `deliverypartner` (`DeliveryPartnerId`),
  CONSTRAINT `fk_feedback_order` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`),
  CONSTRAINT `fk_feedback_restaurant` FOREIGN KEY (`RestaurantId`) REFERENCES `restaurant` (`RestaurantId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `menuitem`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `menuitem` (
  `MenuItemId` int NOT NULL AUTO_INCREMENT,
  `RestaurantId` int NOT NULL,
  `CuisineId` int NOT NULL,
  `ItemName` varchar(100) NOT NULL,
  `Description` text,
  `Price` decimal(10,2) NOT NULL,
  `AvailabilityStatus` enum('Available','OutOfStock','Discontinued') DEFAULT 'Available',
  `ImageUrl` varchar(255) DEFAULT NULL,
  `IsVegetarian` tinyint(1) NOT NULL DEFAULT '0',
  PRIMARY KEY (`MenuItemId`),
  KEY `fk_menu_restaurant` (`RestaurantId`),
  KEY `fk_menu_cuisine` (`CuisineId`),
  CONSTRAINT `fk_menu_cuisine` FOREIGN KEY (`CuisineId`) REFERENCES `cuisine` (`CuisineId`) ON DELETE CASCADE,
  CONSTRAINT `fk_menu_restaurant` FOREIGN KEY (`RestaurantId`) REFERENCES `restaurant` (`RestaurantId`) ON DELETE CASCADE
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `menuitemrating`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `menuitemrating` (
  `MenuItemRatingId` int NOT NULL AUTO_INCREMENT,
  `OrderItemId` int NOT NULL,
  `CustomerId` int NOT NULL,
  `Rating` int NOT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`MenuItemRatingId`),
  UNIQUE KEY `OrderItemId` (`OrderItemId`,`CustomerId`),
  KEY `CustomerId` (`CustomerId`),
  CONSTRAINT `menuitemrating_ibfk_1` FOREIGN KEY (`OrderItemId`) REFERENCES `orderitem` (`OrderItemId`),
  CONSTRAINT `menuitemrating_ibfk_2` FOREIGN KEY (`CustomerId`) REFERENCES `customer` (`CustomerId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `orderitem`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orderitem` (
  `OrderItemId` int NOT NULL AUTO_INCREMENT,
  `OrderId` int NOT NULL,
  `MenuItemId` int NOT NULL,
  `Quantity` int NOT NULL,
  `UnitPrice` decimal(10,2) NOT NULL,
  `TotalPrice` decimal(10,2) NOT NULL,
  PRIMARY KEY (`OrderItemId`),
  UNIQUE KEY `uq_order_menuitem` (`OrderId`,`MenuItemId`),
  KEY `fk_orderitem_menu` (`MenuItemId`),
  CONSTRAINT `fk_orderitem_menu` FOREIGN KEY (`MenuItemId`) REFERENCES `menuitem` (`MenuItemId`),
  CONSTRAINT `fk_orderitem_order` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`) ON DELETE CASCADE,
  CONSTRAINT `chk_orderitem_quantity` CHECK ((`Quantity` > 0))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `orders`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `OrderId` int NOT NULL AUTO_INCREMENT,
  `CustomerId` int NOT NULL,
  `RestaurantId` int NOT NULL,
  `DeliveryPartnerId` int DEFAULT NULL,
  `CouponId` int DEFAULT NULL,
  `OrderDate` datetime DEFAULT CURRENT_TIMESTAMP,
  `DeliveryAddress` text NOT NULL,
  `Latitude` decimal(10,8) NOT NULL,
  `Longitude` decimal(11,8) NOT NULL,
  `Subtotal` decimal(10,2) NOT NULL,
  `DiscountAmount` decimal(10,2) DEFAULT '0.00',
  `DeliveryFee` decimal(10,2) DEFAULT '0.00',
  `TipAmount` decimal(10,2) DEFAULT '0.00',
  `TotalAmount` decimal(10,2) NOT NULL,
  `PaymentMethod` varchar(50) DEFAULT NULL,
  `PaymentStatus` enum('Pending','Paid','Failed','Refunded') DEFAULT 'Pending',
  `RestaurantResponse` enum('Pending','Accepted','Rejected','Timeout') NOT NULL,
  `OrderStatus` enum('Placed','Preparing','ReadyForPickup','Assigned','PickedUp','OutForDelivery','Delivered','Cancelled') DEFAULT NULL,
  `EstimatedDeliveryTime` datetime DEFAULT NULL,
  `DeliveryOTP` int DEFAULT NULL,
  `CancellationReason` varchar(255) DEFAULT NULL,
  `PlatformFee` decimal(10,2) NOT NULL DEFAULT '0.00',
  `PlatformCommissionPercentage` decimal(5,2) NOT NULL DEFAULT '20.00',
  `PlatformCommissionAmount` decimal(10,2) NOT NULL DEFAULT '0.00',
  `RestaurantEarnings` decimal(10,2) NOT NULL DEFAULT '0.00',
  `DeliveryPartnerEarnings` decimal(10,2) NOT NULL DEFAULT '0.00',
  `CancelledBy` varchar(50) DEFAULT NULL,
  `RestaurantResponseDeadline` datetime DEFAULT NULL,
  PRIMARY KEY (`OrderId`),
  KEY `fk_order_customer` (`CustomerId`),
  KEY `fk_order_restaurant` (`RestaurantId`),
  KEY `fk_order_partner` (`DeliveryPartnerId`),
  KEY `fk_order_coupon` (`CouponId`),
  CONSTRAINT `fk_order_coupon` FOREIGN KEY (`CouponId`) REFERENCES `coupon` (`CouponId`),
  CONSTRAINT `fk_order_customer` FOREIGN KEY (`CustomerId`) REFERENCES `customer` (`CustomerId`),
  CONSTRAINT `fk_order_partner` FOREIGN KEY (`DeliveryPartnerId`) REFERENCES `deliverypartner` (`DeliveryPartnerId`),
  CONSTRAINT `fk_order_restaurant` FOREIGN KEY (`RestaurantId`) REFERENCES `restaurant` (`RestaurantId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `platformsettings`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `platformsettings` (
  `PlatformSettingsId` int NOT NULL AUTO_INCREMENT,
  `RestaurantSearchRadius` decimal(5,2) NOT NULL,
  `PartnerAssignmentRadius` decimal(5,2) NOT NULL,
  `PlatformCommissionPercentage` decimal(5,2) NOT NULL,
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  `UpdatedAt` datetime DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  `AverageDeliverySpeed` decimal(10,2) NOT NULL DEFAULT '30.00',
  `BaseDeliveryFee` decimal(10,2) NOT NULL DEFAULT '20.00',
  `DeliveryFeePerKm` decimal(10,2) NOT NULL DEFAULT '8.00',
  `MinimumDeliveryFee` decimal(10,2) NOT NULL DEFAULT '25.00',
  `MaximumDeliveryFee` decimal(10,2) NOT NULL DEFAULT '120.00',
  `PlatformFeePercentage` decimal(10,2) NOT NULL DEFAULT '2.00',
  `DeliveryPartnerResponseTimeoutMinutes` int NOT NULL DEFAULT '3',
  `MinimumDeliveryTimeMinutes` int NOT NULL DEFAULT '5',
  `RestaurantResponseTimeoutMinutes` int NOT NULL DEFAULT '5',
  PRIMARY KEY (`PlatformSettingsId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `restaurant`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `restaurant` (
  `RestaurantId` int NOT NULL AUTO_INCREMENT,
  `RestaurantOwnerId` int NOT NULL,
  `RestaurantName` varchar(100) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `ContactNumber` varchar(15) NOT NULL,
  `Location` varchar(255) NOT NULL,
  `City` varchar(50) NOT NULL,
  `Pincode` varchar(10) NOT NULL,
  `Latitude` decimal(10,8) NOT NULL,
  `Longitude` decimal(11,8) NOT NULL,
  `PreparationTime` int NOT NULL,
  `OpeningTime` time NOT NULL,
  `ClosingTime` time NOT NULL,
  `RestaurantRating` decimal(3,2) DEFAULT '0.00',
  `ApprovalStatus` enum('Pending','Approved','Rejected','Suspended') DEFAULT 'Pending',
  `IsActive` tinyint(1) DEFAULT '1',
  `CreatedAt` datetime DEFAULT CURRENT_TIMESTAMP,
  `TotalRatings` int DEFAULT '0',
  `IsAcceptingOrders` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`RestaurantId`),
  KEY `fk_restaurant_owner` (`RestaurantOwnerId`),
  CONSTRAINT `fk_restaurant_owner` FOREIGN KEY (`RestaurantOwnerId`) REFERENCES `restaurantowner` (`RestaurantOwnerId`) ON DELETE CASCADE,
  CONSTRAINT `chk_restaurant_contact` CHECK (regexp_like(`ContactNumber`,_utf8mb4'^[6-9][0-9]{9}$')),
  CONSTRAINT `chk_restaurant_email` CHECK (regexp_like(`Email`,_utf8mb4'^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$')),
  CONSTRAINT `chk_restaurant_pincode` CHECK (regexp_like(`Pincode`,_utf8mb4'^[0-9]{6}$'))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `restaurantowner`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `restaurantowner` (
  `RestaurantOwnerId` int NOT NULL AUTO_INCREMENT,
  `UserId` int NOT NULL,
  `FirstName` varchar(50) NOT NULL,
  `LastName` varchar(50) NOT NULL,
  `ContactNumber` varchar(15) NOT NULL,
  PRIMARY KEY (`RestaurantOwnerId`),
  UNIQUE KEY `UserId` (`UserId`),
  UNIQUE KEY `ContactNumber` (`ContactNumber`),
  CONSTRAINT `fk_owner_user` FOREIGN KEY (`UserId`) REFERENCES `user` (`UserId`) ON DELETE CASCADE,
  CONSTRAINT `chk_owner_contact` CHECK (regexp_like(`ContactNumber`,_utf8mb4'^[6-9][0-9]{9}$'))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `supportissues`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supportissues` (
  `SupportIssueId` int NOT NULL AUTO_INCREMENT,
  `OrderId` int DEFAULT NULL,
  `ReportedByUserId` int NOT NULL,
  `IssueType` varchar(50) NOT NULL,
  `Description` varchar(1000) NOT NULL,
  `Status` enum('Open','InProgress','Resolved','Rejected') NOT NULL DEFAULT 'Open',
  `Priority` enum('Low','Medium','High','Critical') NOT NULL DEFAULT 'Medium',
  `ResolutionType` varchar(50) DEFAULT NULL,
  `Resolution` varchar(1000) DEFAULT NULL,
  `ResolvedByAdminId` int DEFAULT NULL,
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `ResolvedAt` datetime DEFAULT NULL,
  PRIMARY KEY (`SupportIssueId`),
  KEY `FK_SupportIssues_Order` (`OrderId`),
  KEY `FK_SupportIssues_Reporter` (`ReportedByUserId`),
  KEY `FK_SupportIssues_Admin` (`ResolvedByAdminId`),
  CONSTRAINT `FK_SupportIssues_Admin` FOREIGN KEY (`ResolvedByAdminId`) REFERENCES `user` (`UserId`),
  CONSTRAINT `FK_SupportIssues_Order` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`OrderId`),
  CONSTRAINT `FK_SupportIssues_Reporter` FOREIGN KEY (`ReportedByUserId`) REFERENCES `user` (`UserId`)
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Table structure for table `user`
--

/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `user` (
  `UserId` int NOT NULL AUTO_INCREMENT,
  `Email` varchar(100) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Role` enum('Admin','Customer','RestaurantOwner','DeliveryPartner') NOT NULL,
  `IsActive` tinyint(1) NOT NULL DEFAULT '1',
  `CreatedAt` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`UserId`),
  UNIQUE KEY `Email` (`Email`),
  CONSTRAINT `chk_user_email` CHECK (regexp_like(`Email`,_utf8mb4'^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\\.[A-Za-z]{2,}$'))
) ENGINE=InnoDB  DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-01 19:56:03
-- Initial platform configuration
INSERT INTO platformsettings (
    PlatformSettingsId,
    RestaurantSearchRadius,
    PartnerAssignmentRadius,
    PlatformCommissionPercentage,
    AverageDeliverySpeed,
    BaseDeliveryFee,
    DeliveryFeePerKm,
    MinimumDeliveryFee,
    MaximumDeliveryFee,
    PlatformFeePercentage,
    DeliveryPartnerResponseTimeoutMinutes,
    MinimumDeliveryTimeMinutes,
    RestaurantResponseTimeoutMinutes
)
VALUES (
    1, 15.00, 5.00, 20.00,
    30.00, 20.00, 8.00, 25.00,
    120.00, 2.00, 3, 5, 5
);
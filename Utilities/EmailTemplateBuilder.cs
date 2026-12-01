namespace FoodDeliveryAPI.Utilities
{
    public static class EmailTemplateBuilder
    {
        
        // ORDER PLACED (To Customer) 
       
        public static string BuildCustomerOrderConfirmation(
            string customerName, 
            int orderId, 
            string restaurantName, 
            DateTime orderDate, 
            string menuItemsHtml, 
            decimal totalAmount,
            int deliveryOtp) 
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; box-shadow: 0 4px 8px rgba(0,0,0,0.05);'>
                <h2 style='color: #2c3e50;'>Hi {customerName},</h2>
                <p>Thank you for placing your order with us. Your order has been successfully placed and has been forwarded to the restaurant for confirmation.</p>
                
                <div style='background-color: #fef9e7; border-left: 4px solid #f1c40f; padding: 10px; margin: 15px 0; border-radius: 4px;'>
                    <p style='margin: 0;'><strong>Delivery OTP:</strong> <span style='font-size: 20px; color: #d35400; font-weight: bold;'>{deliveryOtp}</span></p>
                    <p style='margin: 5px 0 0 0; font-size: 13px; color: #7f8c8d;'>Please share this PIN with your delivery partner to receive your order.</p>
                </div>

                <h3 style='border-bottom: 2px solid #3498db; padding-bottom: 5px; color: #2c3e50;'>Order Details</h3>
                <p style='margin: 5px 0;'><strong>Order ID:</strong> {orderId}</p>
                <p style='margin: 5px 0;'><strong>Restaurant:</strong> {restaurantName}</p>
                <p style='margin: 5px 0;'><strong>Order Date:</strong> {orderDate:MM/dd/yyyy HH:mm:ss}</p>
                
                <table style='width: 100%; border-collapse: collapse; margin: 15px 0;'>
                    <thead>
                        <tr style='border-bottom: 1px solid #ccc; text-align: left;'>
                            <th style='padding-bottom: 5px;'>Menu Item</th>
                            <th style='padding-bottom: 5px; text-align: center;'>Quantity</th>
                        </tr>
                    </thead>
                    <tbody>
                        {menuItemsHtml}
                    </tbody>
                </table>
                
                <p style='font-size: 16px;'><strong>Total Amount:</strong> <span style='color: #27ae60;'>₹{totalAmount}</span></p>
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d; text-align: center;'>Team Food Delivery</p>
            </div>";
        }

     
        //  NEW ORDER (To Restaurant)
       
     public static string BuildRestaurantNewOrderNotification(
    string restaurantName,
    int orderId,
    string customerName,
   DateTime orderDate,
    string menuItemsHtml,
    decimal totalAmount)
{
    return $@"
    <div style='font-family: Arial, sans-serif;
                color:#333;
                line-height:1.6;
                max-width:600px;
                margin:0 auto;
                border:1px solid #e0e0e0;
                border-radius:8px;
                padding:20px;
                box-shadow:0 4px 8px rgba(0,0,0,0.05);'>

        <h2 style='color:#2c3e50;'>Hello {restaurantName} Team,</h2>

        <p>
            A new customer order has been received for
            <strong>{restaurantName}</strong>.
            Please review the order details below and respond at the earliest to
            ensure timely preparation and delivery.
        </p>

        <div style='background-color:#fff8e1;
                    border-left:5px solid #f39c12;
                    padding:15px;
                    border-radius:4px;
                    margin:20px 0;'>

            <strong style='color:#d35400;'>Action Required</strong>

            <p style='margin-top:8px;'>
                Log in to your Restaurant Dashboard and
                <strong>Accept</strong> or
                <strong>Reject</strong> this order.
            </p>

        </div>

        <h3 style='border-bottom:2px solid #3498db;
                   padding-bottom:5px;
                   color:#2c3e50;'>
            Order Details
        </h3>

        <p><strong>Order ID:</strong> #{orderId}</p>
        <p><strong>Customer Name:</strong> {customerName}</p>
        <p><strong>Restaurant:</strong> {restaurantName}</p>
        <p><strong>Order Date:</strong> {orderDate:dd MMM yyyy hh:mm tt}</p>

        <table style='width:100%;
                      border-collapse:collapse;
                      margin-top:20px;
                      margin-bottom:20px;'>

            <thead>
                <tr style='background-color:#f8f9fa;
                           border-bottom:1px solid #ddd;'>
                    <th style='padding:10px;text-align:left;'>Menu Item</th>
                    <th style='padding:10px;text-align:center;'>Quantity</th>
                </tr>
            </thead>

            <tbody>
                {menuItemsHtml}
            </tbody>

        </table>

        <div style='background:#ecf9f1;
                    border-left:5px solid #27ae60;
                    padding:12px;
                    border-radius:4px;'>

            <strong>Total Order Value</strong>

            <div style='font-size:22px;
                        color:#27ae60;
                        font-weight:bold;
                        margin-top:5px;'>
                ₹{totalAmount}
            </div>

        </div>

        <hr style='margin:25px 0;
                   border:0;
            border-top:1px solid #ddd;'>

        <p style='font-size:13px;
                  color:#7f8c8d;
                  text-align:center;'>

            Thank you for partnering with Food Delivery.<br/>
            Fast responses help improve customer satisfaction and delivery experience.

        </p>

    </div>";
}

     
       //ORDER ACCEPTED (To Customer)
        
        public static string BuildOrderAcceptedNotification(
            string customerName, 
            int orderId, 
            string restaurantName, 
            string menuItemsHtml, 
            decimal totalAmount)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; box-shadow: 0 4px 8px rgba(0,0,0,0.05);'>
                <h2 style='color: #2c3e50;'>Hi {customerName},</h2>
                <p>Your order has been accepted by <strong>{restaurantName}</strong>.</p>
                
                <h3 style='border-bottom: 2px solid #3498db; padding-bottom: 5px; color: #2c3e50;'>Order Details</h3>
                <p style='margin: 5px 0;'><strong>Order ID:</strong> {orderId}</p>
                <p style='margin: 5px 0;'><strong>Restaurant:</strong> {restaurantName}</p>
                
                <table style='width: 100%; border-collapse: collapse; margin: 15px 0;'>
                    <thead>
                        <tr style='border-bottom: 1px solid #ccc; text-align: left;'>
                            <th style='padding-bottom: 5px;'>Menu Item</th>
                            <th style='padding-bottom: 5px; text-align: center;'>Quantity</th>
                        </tr>
                    </thead>
                    <tbody>
                        {menuItemsHtml}
                    </tbody>
                </table>
                
                <p style='font-size: 16px;'><strong>Total Amount:</strong> <span style='color: #27ae60;'>₹{totalAmount}</span></p>
                <p style='margin-top: 20px;'>A delivery partner will be assigned shortly, and you'll receive updates as your order progresses.</p>
                
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d; text-align: center;'>Thank you for choosing us.<br/>Team Food Delivery</p>
            </div>";
        }

        // NEW ORDER ASSIGNED (To Delivery Partner)
       
        public static string BuildDeliveryPartnerAssignedNotification(
            string partnerName, 
            int orderId, 
            string restaurantName, 
            string pickupLocation, 
            string customerName, 
            string customerEmail, 
            string menuItemsHtml, 
            string deliveryAddress)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; background-color: #f4f6f7;'>
                <h2 style='color: #8e44ad;'>Hi {partnerName},</h2>
                <p>A new order has been assigned to you.</p>
                
                <h3 style='border-bottom: 2px solid #8e44ad; padding-bottom: 5px; color: #2c3e50;'>Order Details</h3>
                <p style='margin: 5px 0;'><strong>Order ID:</strong> {orderId}</p>
                
                <div style='background: #fff; padding: 10px; border-radius: 4px; margin: 15px 0; border: 1px solid #ddd;'>
                    <p style='margin: 5px 0;'><strong>Restaurant:</strong> {restaurantName}</p>
                    <p style='margin: 5px 0;'><strong>Pickup Location:</strong> {pickupLocation}</p>
                </div>

                <div style='background: #fff; padding: 10px; border-radius: 4px; margin: 15px 0; border: 1px solid #ddd;'>
                    <p style='margin: 5px 0;'><strong>Customer Name:</strong> {customerName}</p>
                    <p style='margin: 5px 0;'><strong>Email:</strong> {customerEmail}</p>
                    <p style='margin: 5px 0;'><strong>Delivery Address:</strong> {deliveryAddress}</p>
                </div>
                
                <h4 style='margin-bottom: 5px; color: #2c3e50;'>Items to Pickup:</h4>
                <table style='width: 100%; border-collapse: collapse; margin-bottom: 15px;'>
                    <tbody>
                        {menuItemsHtml}
                    </tbody>
                </table>
                
                <p style='margin-top: 20px;'>Please pick up the order from the restaurant and deliver it to the customer at the specified address.</p>
                
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d; text-align: center;'>Thank you,<br/>Team Food Delivery</p>
            </div>";
        }

       
        // 5. ORDER PICKED UP (To Customer)
       
        public static string BuildOrderPickedUpNotification(
            string customerName, 
            int orderId, 
            string restaurantName, 
            string menuItemsHtml, 
            int estimatedDeliveryMinutes)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; box-shadow: 0 4px 8px rgba(0,0,0,0.05);'>
                <h2 style='color: #2c3e50;'>Hi {customerName},</h2>
                <p>Your order has been picked up by our delivery partner and is on its way.</p>
                
                <h3 style='border-bottom: 2px solid #3498db; padding-bottom: 5px; color: #2c3e50;'>Order Details</h3>
                <p style='margin: 5px 0;'><strong>Order ID:</strong> {orderId}</p>
                <p style='margin: 5px 0;'><strong>Restaurant:</strong> {restaurantName}</p>
                
                <table style='width: 100%; border-collapse: collapse; margin: 15px 0;'>
                    <thead>
                        <tr style='border-bottom: 1px solid #ccc; text-align: left;'>
                            <th style='padding-bottom: 5px;'>Menu Item</th>
                            <th style='padding-bottom: 5px; text-align: center;'>Quantity</th>
                        </tr>
                    </thead>
                    <tbody>
                        {menuItemsHtml}
                    </tbody>
                </table>
                
                <p style='font-size: 16px; margin-top: 20px;'><strong>Estimated Delivery Time:</strong> <span style='color: #e67e22;'>{estimatedDeliveryMinutes} mins</span></p>
                
                <p>We appreciate your patience and hope you enjoy your meal!</p>
                
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d; text-align: center;'>Thank you for choosing us.<br/>Team Food Delivery</p>
            </div>";
        }

        
        // 6. OUT FOR DELIVERY (To Customer)
        
        public static string BuildOutForDeliveryNotification(
            string customerName, 
            int orderId, 
            string restaurantName)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; box-shadow: 0 4px 8px rgba(0,0,0,0.05);'>
                <h2 style='color: #2c3e50;'>Hi {customerName},</h2>
                <p>Great news! Your order from <strong>{restaurantName}</strong> is out for delivery.</p>
                
                <p style='font-size: 16px;'>Your delivery partner is nearby and will be arriving shortly to drop off your Order <strong>#{orderId}</strong>.</p>
                <p>Please keep your Delivery OTP ready.</p>
                
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d; text-align: center;'>Thank you for choosing us.<br/>Team Food Delivery</p>
            </div>";
        }

        
        // 7. DELIVERED (To Customer)
        
        public static string BuildOrderDeliveredNotification(
            string customerName, 
            int orderId, 
            string restaurantName)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; box-shadow: 0 4px 8px rgba(0,0,0,0.05); text-align: center;'>
                <h2 style='color: #27ae60;'>Enjoy Your Meal, {customerName}! 🍽️</h2>
                <p>Your order <strong>#{orderId}</strong> from <strong>{restaurantName}</strong> has been successfully delivered.</p>
                
                <p style='margin-top: 20px;'>We hope you enjoy your food! If you loved it, please don't forget to leave a rating and review for the restaurant and the delivery partner in your app.</p>
                
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d;'>Thank you for ordering with us.<br/>Team Food Delivery</p>
            </div>";
        }

        // 8. CANCELLED (To Customer)

        public static string BuildOrderCancelledNotification(
            string customerName, 
            int orderId, 
            string restaurantName)
        {
            return $@"
            <div style='font-family: Arial, sans-serif; color: #333; line-height: 1.6; max-width: 600px; margin: 0 auto; border: 1px solid #e0e0e0; border-radius: 8px; padding: 20px; border-top: 5px solid #e74c3c;'>
                <h2 style='color: #e74c3c;'>Hi {customerName},</h2>
                <p>We are writing to let you know that your order <strong>#{orderId}</strong> from <strong>{restaurantName}</strong> has been cancelled.</p>
                
                <p>If you have already paid for this order, a refund has been initiated and will reflect in your original payment method based on your bank's processing time.</p>
                
                <p>We apologize for any inconvenience this may have caused and hope to serve you again soon.</p>
                
                <hr style='border: 0; border-top: 1px solid #e0e0e0; margin: 20px 0;' />
                <p style='font-size: 12px; color: #7f8c8d; text-align: center;'>If you need help, please reach out to our support.<br/>Team Food Delivery</p>
            </div>";
        }
    }
}
namespace Core.Common.Outputs.MercadoPago;

public class PagamentoValidoResponse
{
    public object accounts_info { get; set; }
    public object[] acquirer_reconciliation { get; set; }
    public Additional_Info additional_info { get; set; }
    public object authorization_code { get; set; }
    public bool binary_mode { get; set; }
    public object brand_id { get; set; }
    public string build_version { get; set; }
    public object call_for_authorize_id { get; set; }
    public bool captured { get; set; }
    public Card card { get; set; }
    public object[] charges_details { get; set; }
    public Charges_Execution_Info charges_execution_info { get; set; }
    public long collector_id { get; set; }
    public object corporation_id { get; set; }
    public object counter_currency { get; set; }
    public decimal? coupon_amount { get; set; }
    public string currency_id { get; set; }
    public DateTime date_approved { get; set; }
    public DateTime date_created { get; set; }
    public DateTime date_last_updated { get; set; }
    public object date_of_expiration { get; set; }
    public object deduction_schema { get; set; }
    public string description { get; set; }
    public object differential_pricing_id { get; set; }
    public string external_reference { get; set; }
    public object[] fee_details { get; set; }
    public object financing_group { get; set; }
    public long id { get; set; }
    public decimal? installments { get; set; }
    public object integrator_id { get; set; }
    public string issuer_id { get; set; }
    public bool live_mode { get; set; }
    public object marketplace_owner { get; set; }
    public object merchant_account_id { get; set; }
    public object merchant_number { get; set; }
    public Metadata metadata { get; set; }
    public DateTime money_release_date { get; set; }
    public object money_release_schema { get; set; }
    public string money_release_status { get; set; }
    public string notification_url { get; set; }
    public string operation_type { get; set; }
    public Order order { get; set; }
    public Payer payer { get; set; }
    public Payment_Method payment_method { get; set; }
    public string payment_method_id { get; set; }
    public string payment_type_id { get; set; }
    public object platform_id { get; set; }
    public Point_Of_Interaction point_of_interaction { get; set; }
    public string pos_id { get; set; }
    public string processing_mode { get; set; }
    public object[] refunds { get; set; }
    public object release_info { get; set; }
    public decimal? shipping_amount { get; set; }
    public object sponsor_id { get; set; }
    public object statement_descriptor { get; set; }
    public string status { get; set; }
    public string status_detail { get; set; }
    public string store_id { get; set; }
    public object tags { get; set; }
    public decimal? taxes_amount { get; set; }
    public decimal? transaction_amount { get; set; }
    public decimal? transaction_amount_refunded { get; set; }
    public Transaction_Details transaction_details { get; set; }
    

    public class Additional_Info
    {
        public string tracking_id { get; set; }
    }

    public class Card
    {
    }

    public class Charges_Execution_Info
    {
        public Internal_Execution internal_execution { get; set; }
    }

    public class Internal_Execution
    {
        public DateTime date { get; set; }
        public string execution_id { get; set; }
    }

    public class Metadata
    {
    }

    public class Order
    {
        public string id { get; set; }
        public string type { get; set; }
    }

    public class Payer
    {
        public string id { get; set; }
    }

    public class Payment_Method
    {
        public string id { get; set; }
        public string issuer_id { get; set; }
        public string type { get; set; }
    }

    public class Point_Of_Interaction
    {
        public Application_Data application_data { get; set; }
        public Business_Info business_info { get; set; }
        public Forward_Data forward_data { get; set; }
        public Location location { get; set; }
        public string sub_type { get; set; }
        public Transaction_Data transaction_data { get; set; }
        public string type { get; set; }
    }

    public class Application_Data
    {
        public object name { get; set; }
        public object operating_system { get; set; }
        public object version { get; set; }
    }

    public class Business_Info
    {
        public string branch { get; set; }
        public string sub_unit { get; set; }
        public string unit { get; set; }
    }

    public class Forward_Data
    {
        public object concept { get; set; }
        public object destination_user_id { get; set; }
        public string input_type { get; set; }
        public object is_payer_holder { get; set; }
        public object marketplace { get; set; }
        public object original_payment_id { get; set; }
        public Tax_Exemption tax_exemption { get; set; }
        public object user_role { get; set; }
    }

    public class Tax_Exemption
    {
        public bool eligible { get; set; }
        public object product { get; set; }
        public object reason { get; set; }
    }

    public class Location
    {
        public string source { get; set; }
        public string state_id { get; set; }
    }

    public class Transaction_Data
    {
        public Bank_Info bank_info { get; set; }
        public object bank_transfer_id { get; set; }
        public object e2e_id { get; set; }
        public object financial_institution { get; set; }
        public Infringement_Notification infringement_notification { get; set; }
        public object merchant_category_code { get; set; }
        public object qr_code { get; set; }
        public object ticket_url { get; set; }
        public object transaction_id { get; set; }
    }

    public class Bank_Info
    {
        public Collector collector { get; set; }
        public object is_same_bank_account_owner { get; set; }
        public object origin_bank_id { get; set; }
        public object origin_wallet_id { get; set; }
        public Payer1 payer { get; set; }
    }

    public class Collector
    {
        public object account_holder_name { get; set; }
        public object account_id { get; set; }
        public object long_name { get; set; }
        public object transfer_account_id { get; set; }
    }

    public class Payer1
    {
        public object account_id { get; set; }
        public object branch { get; set; }
        public object external_account_id { get; set; }
        public object id { get; set; }
        public Identification identification { get; set; }
        public object is_end_consumer { get; set; }
        public object long_name { get; set; }
    }

    public class Identification
    {
    }

    public class Infringement_Notification
    {
        public object status { get; set; }
        public object type { get; set; }
    }

    public class Transaction_Details
    {
        public object acquirer_reference { get; set; }
        public object bank_transfer_id { get; set; }
        public object external_resource_url { get; set; }
        public object financial_institution { get; set; }
        public decimal? installment_amount { get; set; }
        public decimal? net_received_amount { get; set; }
        public decimal? overpaid_amount { get; set; }
        public object payable_deferral_period { get; set; }
        public object payment_method_reference_id { get; set; }
        public decimal? total_paid_amount { get; set; }
        public object transaction_id { get; set; }
    }

}

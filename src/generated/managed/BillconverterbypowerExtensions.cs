//------------------------------------------------------------
// Copyright (c) Microsoft Corporation.  All rights reserved.
//------------------------------------------------------------

namespace Microsoft.Azure.Workflows.Sdk.Connectors.Billconverterbypower
{
    using System.Linq.Expressions;
    using Microsoft.Azure.Workflows.Sdk.Expressions;
    using System.Runtime.Serialization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    public class BillconverterbypowerActions([ConnectionName] string connectionId)
    {
        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A002AV01CV01ExtractXmlFromInvoicePdf, ApiConnectionActionConfiguration> T10A002AV01CV01ExtractXmlFromInvoicePdf(Expression<Func<DtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdfInput>> dtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdf)
        {
            var __workflow_dtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdf = WorkflowExpression.Compile(dtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdf, nameof(dtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdf), required: true);
            return new DeferredBodyAction<DtoResponseT10A002AV01CV01ExtractXmlFromInvoicePdf, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V01/T10_A002_AV01_CV01_ExtractXmlFromInvoicePdf";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdf);
                return new ApiConnectionAction<DtoResponseT10A002AV01CV01ExtractXmlFromInvoicePdf>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A003AV01CV01ConvertXmlInvoiceToPdf, ApiConnectionActionConfiguration> T10A003AV01CV01ConvertXmlInvoiceToPdf(Expression<Func<DtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdfInput>> dtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdf)
        {
            var __workflow_dtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdf = WorkflowExpression.Compile(dtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdf, nameof(dtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdf), required: true);
            return new DeferredBodyAction<DtoResponseT10A003AV01CV01ConvertXmlInvoiceToPdf, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V01/T10_A003_AV01_CV01_ConvertXmlInvoiceToPdf";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdf);
                return new ApiConnectionAction<DtoResponseT10A003AV01CV01ConvertXmlInvoiceToPdf>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A005AV01CV02ValidateIban, ApiConnectionActionConfiguration> T10A005AV01CV02ValidateIban(Expression<Func<DtoRequestT10A005AV01CV02ValidateIbanInput>> dtoRequestT10A005AV01CV02ValidateIban)
        {
            var __workflow_dtoRequestT10A005AV01CV02ValidateIban = WorkflowExpression.Compile(dtoRequestT10A005AV01CV02ValidateIban, nameof(dtoRequestT10A005AV01CV02ValidateIban), required: true);
            return new DeferredBodyAction<DtoResponseT10A005AV01CV02ValidateIban, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V02/T10_A005_AV01_CV02_ValidateIban";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A005AV01CV02ValidateIban);
                return new ApiConnectionAction<DtoResponseT10A005AV01CV02ValidateIban>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A006AV01CV02ValidateVatId, ApiConnectionActionConfiguration> T10A006AV01CV02ValidateVatId(Expression<Func<DtoRequestT10A006AV01CV02ValidateVatIdInput>> dtoRequestT10A006AV01CV02ValidateVatId)
        {
            var __workflow_dtoRequestT10A006AV01CV02ValidateVatId = WorkflowExpression.Compile(dtoRequestT10A006AV01CV02ValidateVatId, nameof(dtoRequestT10A006AV01CV02ValidateVatId), required: true);
            return new DeferredBodyAction<DtoResponseT10A006AV01CV02ValidateVatId, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V02/T10_A006_AV01_CV02_ValidateVatId";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A006AV01CV02ValidateVatId);
                return new ApiConnectionAction<DtoResponseT10A006AV01CV02ValidateVatId>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A008AV01CV03ExtractDataFromDocument, ApiConnectionActionConfiguration> T10A008AV01CV03ExtractDataFromDocument(Expression<Func<DtoRequestT10A008AV01CV03ExtractDataFromDocumentInput>> dtoRequestT10A008AV01CV03ExtractDataFromDocument)
        {
            var __workflow_dtoRequestT10A008AV01CV03ExtractDataFromDocument = WorkflowExpression.Compile(dtoRequestT10A008AV01CV03ExtractDataFromDocument, nameof(dtoRequestT10A008AV01CV03ExtractDataFromDocument), required: true);
            return new DeferredBodyAction<DtoResponseT10A008AV01CV03ExtractDataFromDocument, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V03/T10_A008_AV01_CV03_ExtractDataFromDocument";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A008AV01CV03ExtractDataFromDocument);
                return new ApiConnectionAction<DtoResponseT10A008AV01CV03ExtractDataFromDocument>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A007AV01CV03ValidateZugferdPdf, ApiConnectionActionConfiguration> T10A007AV01CV03ValidateZugferdPdf(Expression<Func<DtoRequestT10A007AV01CV03ValidateZugferdPdfInput>> dtoRequestT10A007AV01CV03ValidateZugferdPdf)
        {
            var __workflow_dtoRequestT10A007AV01CV03ValidateZugferdPdf = WorkflowExpression.Compile(dtoRequestT10A007AV01CV03ValidateZugferdPdf, nameof(dtoRequestT10A007AV01CV03ValidateZugferdPdf), required: true);
            return new DeferredBodyAction<DtoResponseT10A007AV01CV03ValidateZugferdPdf, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V03/T10_A007_AV01_CV03_ValidateZugferdPdf";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A007AV01CV03ValidateZugferdPdf);
                return new ApiConnectionAction<DtoResponseT10A007AV01CV03ValidateZugferdPdf>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A001AV04CV04ConvertInvoiceToZugferdPdf, ApiConnectionActionConfiguration> T10A001AV04CV04ConvertInvoiceToZugferdPdf(Expression<Func<DtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdfInput>> dtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdf)
        {
            var __workflow_dtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdf = WorkflowExpression.Compile(dtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdf, nameof(dtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdf), required: true);
            return new DeferredBodyAction<DtoResponseT10A001AV04CV04ConvertInvoiceToZugferdPdf, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V04/T10_A001_AV04_CV04_ConvertInvoiceToZugferdPdf";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdf);
                return new ApiConnectionAction<DtoResponseT10A001AV04CV04ConvertInvoiceToZugferdPdf>(callPayload);
            });
        }

        [ConnectorOperation(Type = ConnectorType.ApiManagement, ConnectorName = "billconverterbypower")]
        public IBodyWorkflowAction<DtoResponseT10A004AV03CV04ExtractInvoiceDataFromScan, ApiConnectionActionConfiguration> T10A004AV03CV04ExtractInvoiceDataFromScan(Expression<Func<DtoRequestT10A004AV03CV04ExtractInvoiceDataFromScanInput>> dtoRequestT10A004AV03CV04ExtractInvoiceDataFromScan)
        {
            var __workflow_dtoRequestT10A004AV03CV04ExtractInvoiceDataFromScan = WorkflowExpression.Compile(dtoRequestT10A004AV03CV04ExtractInvoiceDataFromScan, nameof(dtoRequestT10A004AV03CV04ExtractInvoiceDataFromScan), required: true);
            return new DeferredBodyAction<DtoResponseT10A004AV03CV04ExtractInvoiceDataFromScan, ApiConnectionActionConfiguration>(() =>
            {
                var apiCallPath = "/api/T10_Bill/V04/T10_A004_AV03_CV04_ExtractInvoiceDataFromScan";
                var apiCallHttpMethod = "post";
                var callPayload = new ApiConnectionActionInput(apiCallPath, apiCallHttpMethod, connectionId);
                callPayload.Body = ExpressionConverter.ConvertO(__workflow_dtoRequestT10A004AV03CV04ExtractInvoiceDataFromScan);
                return new ApiConnectionAction<DtoResponseT10A004AV03CV04ExtractInvoiceDataFromScan>(callPayload);
            });
        }
    }

    public class BillconverterbypowerTriggers([ConnectionName] string connectionId)
    {
    }

    public class DtoResponseT10A002AV01CV01ExtractXmlFromInvoicePdf
    {
        [JsonProperty("xml")]
        public string Xml { get; set; }
    }

    public class DtoRequestT10A002AV01CV01ExtractXmlFromInvoicePdfInput
    {
        [JsonProperty("invoicePdf")]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent InvoicePdf { get; set; }
    }

    public class DtoResponseT10A003AV01CV01ConvertXmlInvoiceToPdf
    {
        [JsonProperty("pdf")]
        public string VisualizedInvoicePdf { get; set; }
    }

    public class DtoRequestT10A003AV01CV01ConvertXmlInvoiceToPdfInput
    {
        [JsonProperty("xml")]
        public string InvoiceXml { get; set; }

        [JsonProperty("type")]
        public string InvoiceType { get; set; }
    }

    public class DtoResponseT10A005AV01CV02ValidateIban
    {
        [JsonProperty("isValid")]
        public bool IsValid { get; set; }

        [JsonProperty("validationMessage")]
        public string ValidationMessage { get; set; }

        [JsonProperty("compactIban")]
        public string CompactIban { get; set; }

        [JsonProperty("formattedIban")]
        public string FormattedIban { get; set; }

        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("countryName")]
        public string CountryName { get; set; }

        [JsonProperty("isSepaCountry")]
        public bool IsSepaCountry { get; set; }

        [JsonProperty("bankName")]
        public string BankName { get; set; }

        [JsonProperty("bic")]
        public string BicSwiftCode { get; set; }

        [JsonProperty("bankCity")]
        public string BankCity { get; set; }

        [JsonProperty("bankPostcode")]
        public string BankPostalCode { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonProperty("bban")]
        public string Bban { get; set; }

        [JsonProperty("notes")]
        public string[] Notes { get; set; }
    }

    public class DtoRequestT10A005AV01CV02ValidateIbanInput
    {
        public DtoRequestT10A005AV01CV02ValidateIbanInput(string iban)
        {
            this.Iban = iban;
        }

        [JsonProperty("iban", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Iban { get; set; }
    }

    public class DtoResponseT10A006AV01CV02ValidateVatId
    {
        [JsonProperty("isValid")]
        public bool IsValid { get; set; }

        [JsonProperty("isFormatValid")]
        public bool IsFormatValid { get; set; }

        [JsonProperty("validationMessage")]
        public string ValidationMessage { get; set; }

        [JsonProperty("compactVatId")]
        public string CompactVatId { get; set; }

        [JsonProperty("countryCode")]
        public string CountryCode { get; set; }

        [JsonProperty("countryName")]
        public string CountryName { get; set; }

        [JsonProperty("companyName")]
        public string CompanyName { get; set; }

        [JsonProperty("companyAddress")]
        public string CompanyAddress { get; set; }

        [JsonProperty("consultationNumber")]
        public string ConsultationNumber { get; set; }

        [JsonProperty("requestDate")]
        public string RequestDate { get; set; }

        [JsonProperty("vatNumber")]
        public string VatNumber { get; set; }

        [JsonProperty("notes")]
        public string[] Notes { get; set; }
    }

    public class DtoRequestT10A006AV01CV02ValidateVatIdInput
    {
        public DtoRequestT10A006AV01CV02ValidateVatIdInput(string vatId)
        {
            this.VatId = vatId;
        }

        [JsonProperty("vatId", DefaultValueHandling = DefaultValueHandling.Include)]
        public string VatId { get; set; }

        [JsonProperty("requesterVatId")]
        public string YourCompanyVatId { get; set; }
    }

    public class DtoResponseT10A008AV01CV03ExtractDataFromDocument
    {
        [JsonProperty("invoiceNumber")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("invoiceDate")]
        public string InvoiceDate { get; set; }

        [JsonProperty("deliveryDate")]
        public string DeliveryDate { get; set; }

        [JsonProperty("currencyCode")]
        public string Currency { get; set; }

        [JsonProperty("buyerReference")]
        public string BuyerReference { get; set; }

        [JsonProperty("buyerOrderNumber")]
        public string OrderNumber { get; set; }

        [JsonProperty("sellerName")]
        public string SellerName { get; set; }

        [JsonProperty("sellerStreet")]
        public string SellerStreet { get; set; }

        [JsonProperty("sellerPostcode")]
        public string SellerPostcode { get; set; }

        [JsonProperty("sellerCity")]
        public string SellerCity { get; set; }

        [JsonProperty("sellerCountry")]
        public string SellerCountry { get; set; }

        [JsonProperty("sellerVatId")]
        public string SellerVatId { get; set; }

        [JsonProperty("sellerEmail")]
        public string SellerEmail { get; set; }

        [JsonProperty("buyerName")]
        public string BuyerName { get; set; }

        [JsonProperty("buyerStreet")]
        public string BuyerStreet { get; set; }

        [JsonProperty("buyerPostcode")]
        public string BuyerPostcode { get; set; }

        [JsonProperty("buyerCity")]
        public string BuyerCity { get; set; }

        [JsonProperty("buyerCountry")]
        public string BuyerCountry { get; set; }

        [JsonProperty("buyerVatId")]
        public string BuyerVatId { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("bic")]
        public string Bic { get; set; }

        [JsonProperty("paymentRecipient")]
        public string PaymentRecipient { get; set; }

        [JsonProperty("paymentTerm")]
        public string PaymentTerm { get; set; }

        [JsonProperty("paymentDueDate")]
        public string PaymentDueDate { get; set; }

        [JsonProperty("totalNetAmount")]
        public double TotalNetAmount { get; set; }

        [JsonProperty("totalVatAmount")]
        public double TotalVatAmount { get; set; }

        [JsonProperty("totalGrossAmount")]
        public double TotalGrossAmount { get; set; }

        [JsonProperty("invoiceLines")]
        public DtoRecognizedInvoiceLineV2[] InvoiceItems { get; set; }

        [JsonProperty("isReadyForEInvoice")]
        public bool ReadyForEInvoice { get; set; }

        [JsonProperty("missingRequiredFields")]
        public string[] MissingRequiredFields { get; set; }

        [JsonProperty("notes")]
        public string[] Notes { get; set; }

        [JsonProperty("needsReview")]
        public bool NeedsReview { get; set; }

        [JsonProperty("checkStatus")]
        public string CheckStatus { get; set; }

        [JsonProperty("checkHints")]
        public DtoCheckHint[] CheckHints { get; set; }

        [JsonProperty("dataSource")]
        public string DataSource { get; set; }

        [JsonProperty("additionalFieldValues")]
        public JToken AdditionalFieldValues { get; set; }

        [JsonProperty("additionalField1Value")]
        public string AdditionalField1Value { get; set; }

        [JsonProperty("additionalField2Value")]
        public string AdditionalField2Value { get; set; }

        [JsonProperty("additionalField3Value")]
        public string AdditionalField3Value { get; set; }

        [JsonProperty("additionalField4Value")]
        public string AdditionalField4Value { get; set; }

        [JsonProperty("additionalField5Value")]
        public string AdditionalField5Value { get; set; }

        [JsonProperty("additionalField6Value")]
        public string AdditionalField6Value { get; set; }

        [JsonProperty("additionalField7Value")]
        public string AdditionalField7Value { get; set; }

        [JsonProperty("additionalField8Value")]
        public string AdditionalField8Value { get; set; }

        [JsonProperty("additionalField9Value")]
        public string AdditionalField9Value { get; set; }

        [JsonProperty("additionalField10Value")]
        public string AdditionalField10Value { get; set; }

        [JsonProperty("additionalFieldDetails")]
        public DtoAdditionalFieldDetail[] AdditionalFieldDetails { get; set; }

        [JsonProperty("documentType")]
        public string DocumentType { get; set; }

        [JsonProperty("documentTypeConfidence")]
        public int DocumentTypeConfidence { get; set; }
    }

    public class DtoRecognizedInvoiceLineV2
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public double Quantity { get; set; }

        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }

        [JsonProperty("unitPrice")]
        public double UnitPrice { get; set; }

        [JsonProperty("vatPercent")]
        public double VatPercent { get; set; }

        [JsonProperty("lineNetAmount")]
        public double LineNetAmount { get; set; }

        [JsonProperty("articleNumber")]
        public string ArticleNumber { get; set; }

        [JsonProperty("grossUnitPrice")]
        public double GrossUnitPrice { get; set; }

        [JsonProperty("discountPercent")]
        public double DiscountPercent { get; set; }

        [JsonProperty("discountAmount")]
        public double DiscountAmount { get; set; }

        [JsonProperty("additionalFieldValues")]
        public JToken AdditionalFieldValues { get; set; }

        [JsonProperty("additionalFieldDetails")]
        public DtoAdditionalFieldDetail[] AdditionalFieldDetails { get; set; }
    }

    public class DtoAdditionalFieldDetail
    {
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("certainty")]
        public int Certainty { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("foundText")]
        public string FoundText { get; set; }

        [JsonProperty("needsReview")]
        public bool NeedsReview { get; set; }
    }

    public class DtoCheckHint
    {
        [JsonProperty("code")]
        public string HintCode { get; set; }

        [JsonProperty("text")]
        public string HintText { get; set; }

        [JsonProperty("field")]
        public string HintField { get; set; }
    }

    public class DtoRequestT10A008AV01CV03ExtractDataFromDocumentInput
    {
        public DtoRequestT10A008AV01CV03ExtractDataFromDocumentInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent documentFile)
        {
            this.DocumentFile = documentFile;
        }

        [JsonProperty("documentFile", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent DocumentFile { get; set; }

        [JsonProperty("additionalInstructions")]
        public string AdditionalInstructions { get; set; }

        [JsonProperty("additionalFields")]
        public DtoAdditionalField[] AdditionalField { get; set; }

        [JsonProperty("readHeaderAndFooterInDetail", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ReadHeaderAndFooterInDetail { get; set; } = true;

        [JsonProperty("validateStandardFields", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ValidateStandardFields { get; set; } = true;

        [JsonProperty("reviewLevel", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ReviewLevel { get; set; } = "Normal";

        [JsonProperty("dataSourceMode", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DataSourceMode { get; set; } = "Auto";
    }

    public class DtoAdditionalField
    {
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("fieldDescription")]
        public string FieldDescription { get; set; }

        [JsonProperty("fieldType", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldType { get; set; } = "Text";

        [JsonProperty("required", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? Required { get; set; } = false;

        [JsonProperty("checkType", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CheckType { get; set; } = "None";

        [JsonProperty("customFormat")]
        public string CustomFormat { get; set; }

        [JsonProperty("appliesTo", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AppliesTo { get; set; } = "Document";
    }

    public class DtoResponseT10A007AV01CV03ValidateZugferdPdf
    {
        [JsonProperty("isValid")]
        public bool IsValid { get; set; }

        [JsonProperty("profile")]
        public string Profile { get; set; }

        [JsonProperty("errors")]
        public DtoZugferdValidationMessage[] Errors { get; set; }

        [JsonProperty("warnings")]
        public DtoZugferdValidationMessage[] Warnings { get; set; }

        [JsonProperty("detectedSyntax")]
        public string DetectedSyntax { get; set; }

        [JsonProperty("xrechnung")]
        public bool XRechnung { get; set; }

        [JsonProperty("invoiceTypeFound")]
        public string InvoiceTypeFound { get; set; }

        [JsonProperty("detectedProfile")]
        public string DetectedProfile { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("summaryGerman")]
        public string SummaryGerman { get; set; }

        [JsonProperty("validatorVersion")]
        public string ValidatorVersion { get; set; }

        [JsonProperty("passed")]
        public bool MeetsRequiredType { get; set; }

        [JsonProperty("checkedInvoiceType")]
        public string CheckedInvoiceType { get; set; }

        [JsonProperty("unmetRequirements")]
        public string[] UnmetRequirements { get; set; }
    }

    public class DtoZugferdValidationMessage
    {
        [JsonProperty("section")]
        public string Section { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("explanation")]
        public string Explanation { get; set; }

        [JsonProperty("explanationGerman")]
        public string ExplanationGerman { get; set; }
    }

    public class DtoRequestT10A007AV01CV03ValidateZugferdPdfInput
    {
        public DtoRequestT10A007AV01CV03ValidateZugferdPdfInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent invoiceFile)
        {
            this.InvoiceFile = invoiceFile;
        }

        [JsonProperty("invoiceFile", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent InvoiceFile { get; set; }

        [JsonProperty("additionalRequirements")]
        public DtoZugferdRequiredField[] AdditionalRequiredField { get; set; }

        [JsonProperty("requiredInvoiceType")]
        public string RequiredInvoiceType { get; set; }
    }

    public class DtoZugferdRequiredField
    {
        public DtoZugferdRequiredField(string requiredField)
        {
            this.RequiredField = requiredField;
        }

        [JsonProperty("requiredField", DefaultValueHandling = DefaultValueHandling.Include)]
        public string RequiredField { get; set; }
    }

    public class DtoResponseT10A001AV04CV04ConvertInvoiceToZugferdPdf
    {
        [JsonProperty("zugferdPdf")]
        public string ZugFeRDPdf { get; set; }

        [JsonProperty("notes")]
        public string[] Notes { get; set; }

        [JsonProperty("fontRepair")]
        public DtoFontRepair FontRepair { get; set; }
    }

    public class DtoFontRepair
    {
        [JsonProperty("status")]
        public string FontRepairStatus { get; set; }

        [JsonProperty("substitutedFonts")]
        public string[] SubstitutedFonts { get; set; }
    }

    public class DtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdfInput
    {
        public DtoRequestT10A001AV04CV04ConvertInvoiceToZugferdPdfInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent invoicePdf, string invoiceNumber, string invoiceDate, string sellerName, string sellerStreet, string sellerPostcode, string sellerCity, string sellerCountry, string buyerName, string buyerStreet, string buyerPostcode, string buyerCity, string buyerCountry, DtoInvoiceLineV4[] invoiceItem)
        {
            this.InvoicePdf = invoicePdf;
            this.InvoiceNumber = invoiceNumber;
            this.InvoiceDate = invoiceDate;
            this.SellerName = sellerName;
            this.SellerStreet = sellerStreet;
            this.SellerPostcode = sellerPostcode;
            this.SellerCity = sellerCity;
            this.SellerCountry = sellerCountry;
            this.BuyerName = buyerName;
            this.BuyerStreet = buyerStreet;
            this.BuyerPostcode = buyerPostcode;
            this.BuyerCity = buyerCity;
            this.BuyerCountry = buyerCountry;
            this.InvoiceItem = invoiceItem;
        }

        [JsonProperty("invoicePdf", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent InvoicePdf { get; set; }

        [JsonProperty("invoiceNumber", DefaultValueHandling = DefaultValueHandling.Include)]
        public string InvoiceNumber { get; set; }

        [JsonProperty("invoiceDate", DefaultValueHandling = DefaultValueHandling.Include)]
        public string InvoiceDate { get; set; }

        [JsonProperty("invoiceTypeCode")]
        public string InvoiceType { get; set; }

        [JsonProperty("deliveryDate")]
        public string DeliveryDate { get; set; }

        [JsonProperty("servicePeriodStart")]
        public string ServicePeriodStart { get; set; }

        [JsonProperty("servicePeriodEnd")]
        public string ServicePeriodEnd { get; set; }

        [JsonProperty("currencyCode")]
        public string Currency { get; set; }

        [JsonProperty("businessProcess")]
        public string BusinessProcess { get; set; }

        [JsonProperty("buyerReference")]
        public string BuyerReference { get; set; }

        [JsonProperty("buyerOrderNumber")]
        public string OrderNumber { get; set; }

        [JsonProperty("contractReference")]
        public string ContractReference { get; set; }

        [JsonProperty("projectReference")]
        public string ProjectReference { get; set; }

        [JsonProperty("invoiceNote")]
        public string InvoiceNote { get; set; }

        [JsonProperty("precedingInvoices")]
        public DtoPrecedingInvoiceV3[] PrecedingInvoices { get; set; }

        [JsonProperty("sellerName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SellerName { get; set; }

        [JsonProperty("sellerIdentifier")]
        public string SellerIdentifier { get; set; }

        [JsonProperty("sellerVatId")]
        public string SellerVatId { get; set; }

        [JsonProperty("sellerTaxNumber")]
        public string SellerTaxNumber { get; set; }

        [JsonProperty("sellerLegalRegistrationId")]
        public string SellerRegistrationId { get; set; }

        [JsonProperty("sellerStreet", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SellerStreet { get; set; }

        [JsonProperty("sellerPostcode", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SellerPostcode { get; set; }

        [JsonProperty("sellerCity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SellerCity { get; set; }

        [JsonProperty("sellerCountry", DefaultValueHandling = DefaultValueHandling.Include)]
        public string SellerCountry { get; set; }

        [JsonProperty("sellerEmail")]
        public string SellerEmail { get; set; }

        [JsonProperty("sellerContactName")]
        public string SellerContactName { get; set; }

        [JsonProperty("sellerContactPhone")]
        public string SellerContactPhone { get; set; }

        [JsonProperty("sellerContactEmail")]
        public string SellerContactEmail { get; set; }

        [JsonProperty("buyerName", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BuyerName { get; set; }

        [JsonProperty("buyerVatId")]
        public string BuyerVatId { get; set; }

        [JsonProperty("buyerStreet", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BuyerStreet { get; set; }

        [JsonProperty("buyerPostcode", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BuyerPostcode { get; set; }

        [JsonProperty("buyerCity", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BuyerCity { get; set; }

        [JsonProperty("buyerCountry", DefaultValueHandling = DefaultValueHandling.Include)]
        public string BuyerCountry { get; set; }

        [JsonProperty("buyerEmail")]
        public string BuyerEmail { get; set; }

        [JsonProperty("buyerContactName")]
        public string BuyerContactName { get; set; }

        [JsonProperty("buyerContactEmail")]
        public string BuyerContactEmail { get; set; }

        [JsonProperty("deliveryName")]
        public string DeliveryName { get; set; }

        [JsonProperty("deliveryStreet")]
        public string DeliveryStreet { get; set; }

        [JsonProperty("deliveryPostcode")]
        public string DeliveryPostcode { get; set; }

        [JsonProperty("deliveryCity")]
        public string DeliveryCity { get; set; }

        [JsonProperty("deliveryCountry")]
        public string DeliveryCountry { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("bic")]
        public string Bic { get; set; }

        [JsonProperty("paymentRecipient")]
        public string PaymentRecipient { get; set; }

        [JsonProperty("paymentInfo")]
        public string PaymentInfo { get; set; }

        [JsonProperty("paymentMeansCode")]
        public string PaymentMeans { get; set; }

        [JsonProperty("paymentTerm")]
        public string PaymentTerm { get; set; }

        [JsonProperty("paymentDueDate")]
        public string PaymentDueDate { get; set; }

        [JsonProperty("skontoTerms")]
        public DtoSkontoTermV3[] CashDiscountTerms { get; set; }

        [JsonProperty("prepaidAmount")]
        public double? PrepaidAmount { get; set; }

        [JsonProperty("taxExemptionReason")]
        public string TaxExemptionReason { get; set; }

        [JsonProperty("taxExemptionReasonCode")]
        public string TaxExemptionReasonCode { get; set; }

        [JsonProperty("invoiceLines", DefaultValueHandling = DefaultValueHandling.Include)]
        public DtoInvoiceLineV4[] InvoiceItem { get; set; }

        [JsonProperty("documentAllowances")]
        public DtoAllowanceChargeV3[] DocumentDiscount { get; set; }

        [JsonProperty("documentCharges")]
        public DtoAllowanceChargeV3[] DocumentCharge { get; set; }

        [JsonProperty("attachments")]
        public DtoAttachmentV3[] Attachments { get; set; }

        [JsonProperty("autoAdjustAttachments")]
        public bool? AutoAdjustAttachments { get; set; }
    }

    public class DtoPrecedingInvoiceV3
    {
        public DtoPrecedingInvoiceV3(string invoiceNumber)
        {
            this.InvoiceNumber = invoiceNumber;
        }

        [JsonProperty("invoiceNumber", DefaultValueHandling = DefaultValueHandling.Include)]
        public string InvoiceNumber { get; set; }

        [JsonProperty("invoiceDate")]
        public string InvoiceDate { get; set; }
    }

    public class DtoSkontoTermV3
    {
        [JsonProperty("days")]
        public int? Days { get; set; }

        [JsonProperty("percent")]
        public double? Percent { get; set; }

        [JsonProperty("baseAmount")]
        public double? BaseAmount { get; set; }
    }

    public class DtoInvoiceLineV4
    {
        public DtoInvoiceLineV4(string description)
        {
            this.Description = description;
        }

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public double? Quantity { get; set; }

        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }

        [JsonProperty("unitPrice")]
        public double? UnitPrice { get; set; }

        [JsonProperty("vatPercent")]
        public double? VatPercent { get; set; }

        [JsonProperty("categoryCode")]
        public string TaxCategoryCode { get; set; }

        [JsonProperty("taxType")]
        public string TaxType { get; set; }

        [JsonProperty("discountPercent")]
        public double? DiscountPercent { get; set; }

        [JsonProperty("discountAmount")]
        public double? DiscountAmount { get; set; }

        [JsonProperty("discountReason")]
        public string DiscountReason { get; set; }

        [JsonProperty("grossUnitPrice")]
        public double? GrossUnitPrice { get; set; }
    }

    public class DtoAllowanceChargeV3
    {
        [JsonProperty("amount")]
        public double? Amount { get; set; }

        [JsonProperty("reason")]
        public string Reason { get; set; }

        [JsonProperty("vatPercent")]
        public double? VatPercent { get; set; }

        [JsonProperty("categoryCode")]
        public string TaxCategoryCode { get; set; }

        [JsonProperty("taxType")]
        public string TaxType { get; set; }
    }

    public class DtoAttachmentV3
    {
        public DtoAttachmentV3(string fileContent, string fileName, string description)
        {
            this.FileContent = fileContent;
            this.FileName = fileName;
            this.Description = description;
        }

        [JsonProperty("content", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileContent { get; set; }

        [JsonProperty("filename", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FileName { get; set; }

        [JsonProperty("description", DefaultValueHandling = DefaultValueHandling.Include)]
        public string Description { get; set; }
    }

    public class DtoResponseT10A004AV03CV04ExtractInvoiceDataFromScan
    {
        [JsonProperty("invoiceNumber")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("invoiceDate")]
        public string InvoiceDate { get; set; }

        [JsonProperty("invoiceTypeCode")]
        public string InvoiceType { get; set; }

        [JsonProperty("deliveryDate")]
        public string DeliveryDate { get; set; }

        [JsonProperty("servicePeriodStart")]
        public string ServicePeriodStart { get; set; }

        [JsonProperty("servicePeriodEnd")]
        public string ServicePeriodEnd { get; set; }

        [JsonProperty("currencyCode")]
        public string Currency { get; set; }

        [JsonProperty("buyerReference")]
        public string BuyerReference { get; set; }

        [JsonProperty("buyerOrderNumber")]
        public string OrderNumber { get; set; }

        [JsonProperty("invoiceNote")]
        public string InvoiceNote { get; set; }

        [JsonProperty("precedingInvoices")]
        public DtoRecognizedPrecedingInvoice[] PrecedingInvoices { get; set; }

        [JsonProperty("sellerName")]
        public string SellerName { get; set; }

        [JsonProperty("sellerStreet")]
        public string SellerStreet { get; set; }

        [JsonProperty("sellerPostcode")]
        public string SellerPostcode { get; set; }

        [JsonProperty("sellerCity")]
        public string SellerCity { get; set; }

        [JsonProperty("sellerCountry")]
        public string SellerCountry { get; set; }

        [JsonProperty("sellerVatId")]
        public string SellerVatId { get; set; }

        [JsonProperty("sellerTaxNumber")]
        public string SellerTaxNumber { get; set; }

        [JsonProperty("sellerLegalRegistrationId")]
        public string SellerRegistrationId { get; set; }

        [JsonProperty("sellerEmail")]
        public string SellerEmail { get; set; }

        [JsonProperty("sellerContactName")]
        public string SellerContactName { get; set; }

        [JsonProperty("sellerContactPhone")]
        public string SellerContactPhone { get; set; }

        [JsonProperty("sellerContactEmail")]
        public string SellerContactEmail { get; set; }

        [JsonProperty("buyerName")]
        public string BuyerName { get; set; }

        [JsonProperty("buyerStreet")]
        public string BuyerStreet { get; set; }

        [JsonProperty("buyerPostcode")]
        public string BuyerPostcode { get; set; }

        [JsonProperty("buyerCity")]
        public string BuyerCity { get; set; }

        [JsonProperty("buyerCountry")]
        public string BuyerCountry { get; set; }

        [JsonProperty("buyerVatId")]
        public string BuyerVatId { get; set; }

        [JsonProperty("buyerEmail")]
        public string BuyerEmail { get; set; }

        [JsonProperty("buyerContactName")]
        public string BuyerContactName { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("bic")]
        public string Bic { get; set; }

        [JsonProperty("paymentRecipient")]
        public string PaymentRecipient { get; set; }

        [JsonProperty("paymentInfo")]
        public string PaymentInfo { get; set; }

        [JsonProperty("paymentMeansCode")]
        public string PaymentMeans { get; set; }

        [JsonProperty("paymentTerm")]
        public string PaymentTerm { get; set; }

        [JsonProperty("paymentDueDate")]
        public string PaymentDueDate { get; set; }

        [JsonProperty("totalNetAmount")]
        public double TotalNetAmount { get; set; }

        [JsonProperty("totalVatAmount")]
        public double TotalVatAmount { get; set; }

        [JsonProperty("totalGrossAmount")]
        public double TotalGrossAmount { get; set; }

        [JsonProperty("prepaidAmount")]
        public double PrepaidAmount { get; set; }

        [JsonProperty("taxExemptionReason")]
        public string TaxExemptionReason { get; set; }

        [JsonProperty("invoiceLines")]
        public DtoRecognizedInvoiceLineV3[] InvoiceItems { get; set; }

        [JsonProperty("isReadyForEInvoice")]
        public bool ReadyForEInvoice { get; set; }

        [JsonProperty("missingRequiredFields")]
        public string[] MissingRequiredFields { get; set; }

        [JsonProperty("notes")]
        public string[] Notes { get; set; }

        [JsonProperty("needsReview")]
        public bool NeedsReview { get; set; }

        [JsonProperty("checkStatus")]
        public string CheckStatus { get; set; }

        [JsonProperty("checkHints")]
        public DtoCheckHint[] CheckHints { get; set; }

        [JsonProperty("dataSource")]
        public string DataSource { get; set; }

        [JsonProperty("additionalFieldValues")]
        public JToken AdditionalFieldValues { get; set; }

        [JsonProperty("additionalField1Value")]
        public string AdditionalField1Value { get; set; }

        [JsonProperty("additionalField2Value")]
        public string AdditionalField2Value { get; set; }

        [JsonProperty("additionalField3Value")]
        public string AdditionalField3Value { get; set; }

        [JsonProperty("additionalField4Value")]
        public string AdditionalField4Value { get; set; }

        [JsonProperty("additionalField5Value")]
        public string AdditionalField5Value { get; set; }

        [JsonProperty("additionalField6Value")]
        public string AdditionalField6Value { get; set; }

        [JsonProperty("additionalField7Value")]
        public string AdditionalField7Value { get; set; }

        [JsonProperty("additionalField8Value")]
        public string AdditionalField8Value { get; set; }

        [JsonProperty("additionalField9Value")]
        public string AdditionalField9Value { get; set; }

        [JsonProperty("additionalField10Value")]
        public string AdditionalField10Value { get; set; }

        [JsonProperty("additionalFieldDetails")]
        public DtoAdditionalFieldDetailV3[] AdditionalFieldDetails { get; set; }
    }

    public class DtoRecognizedPrecedingInvoice
    {
        [JsonProperty("invoiceNumber")]
        public string InvoiceNumber { get; set; }

        [JsonProperty("invoiceDate")]
        public string InvoiceDate { get; set; }
    }

    public class DtoRecognizedInvoiceLineV3
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("quantity")]
        public double Quantity { get; set; }

        [JsonProperty("unitCode")]
        public string UnitCode { get; set; }

        [JsonProperty("unitPrice")]
        public double UnitPrice { get; set; }

        [JsonProperty("vatPercent")]
        public double VatPercent { get; set; }

        [JsonProperty("lineNetAmount")]
        public double LineNetAmount { get; set; }

        [JsonProperty("articleNumber")]
        public string ArticleNumber { get; set; }

        [JsonProperty("grossUnitPrice")]
        public double GrossUnitPrice { get; set; }

        [JsonProperty("discountPercent")]
        public double DiscountPercent { get; set; }

        [JsonProperty("discountAmount")]
        public double DiscountAmount { get; set; }

        [JsonProperty("discountReason")]
        public string DiscountReason { get; set; }

        [JsonProperty("discountReasonCode")]
        public string DiscountReasonCode { get; set; }

        [JsonProperty("discountBaseAmount")]
        public double DiscountBaseAmount { get; set; }

        [JsonProperty("additionalFieldValues")]
        public JToken AdditionalFieldValues { get; set; }

        [JsonProperty("additionalFieldDetails")]
        public DtoAdditionalFieldDetailV3[] AdditionalFieldDetails { get; set; }
    }

    public class DtoAdditionalFieldDetailV3
    {
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("value")]
        public string Value { get; set; }

        [JsonProperty("certainty")]
        public int Certainty { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("foundText")]
        public string FoundText { get; set; }

        [JsonProperty("needsReview")]
        public bool NeedsReview { get; set; }
    }

    public class DtoRequestT10A004AV03CV04ExtractInvoiceDataFromScanInput
    {
        public DtoRequestT10A004AV03CV04ExtractInvoiceDataFromScanInput(global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent invoiceFile)
        {
            this.InvoiceFile = invoiceFile;
        }

        [JsonProperty("invoiceFile", DefaultValueHandling = DefaultValueHandling.Include)]
        public global::Microsoft.Azure.Workflows.Sdk.WorkflowBinaryContent InvoiceFile { get; set; }

        [JsonProperty("additionalInstructions")]
        public string AdditionalInstructions { get; set; }

        [JsonProperty("replaceDefaultInstructions", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ReplaceDefaultInstructions { get; set; } = false;

        [JsonProperty("additionalFields")]
        public DtoAdditionalFieldV3[] AdditionalField { get; set; }

        [JsonProperty("readHeaderAndFooterInDetail", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ReadHeaderAndFooterInDetail { get; set; } = true;

        [JsonProperty("validateStandardFields", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? ValidateStandardFields { get; set; } = true;

        [JsonProperty("reviewLevel", DefaultValueHandling = DefaultValueHandling.Include)]
        public string ReviewLevel { get; set; } = "Normal";

        [JsonProperty("dataSourceMode", DefaultValueHandling = DefaultValueHandling.Include)]
        public string DataSourceMode { get; set; } = "Auto";
    }

    public class DtoAdditionalFieldV3
    {
        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("fieldDescription")]
        public string FieldDescription { get; set; }

        [JsonProperty("fieldType", DefaultValueHandling = DefaultValueHandling.Include)]
        public string FieldType { get; set; } = "Text";

        [JsonProperty("required", DefaultValueHandling = DefaultValueHandling.Include)]
        public bool? Required { get; set; } = false;

        [JsonProperty("checkType", DefaultValueHandling = DefaultValueHandling.Include)]
        public string CheckType { get; set; } = "None";

        [JsonProperty("customFormat")]
        public string CustomFormat { get; set; }

        [JsonProperty("appliesTo", DefaultValueHandling = DefaultValueHandling.Include)]
        public string AppliesTo { get; set; } = "Document";
    }
}

namespace Microsoft.Azure.Workflows.Sdk
{
    using Microsoft.Azure.Workflows.Sdk.Connectors.Billconverterbypower;

    public partial class WorkflowManagedActions
    {
        public BillconverterbypowerActions Billconverterbypower(string connectionId) => new BillconverterbypowerActions(connectionId);
    }

    public partial class WorkflowManagedTriggers
    {
        public BillconverterbypowerTriggers Billconverterbypower(string connectionId) => new BillconverterbypowerTriggers(connectionId);
    }
}
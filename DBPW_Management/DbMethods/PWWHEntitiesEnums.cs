using System.ComponentModel;
using System.Reflection;


namespace Imectools.PWWarehouse.Shared.EntitiesEnums
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Globalization;
    using System.Resources;

    /// <summary>
    /// Tomado del Share de la solucion de PW_Bodegas
    /// </summary>
    public class PWWHEntitiesEnums
    {
        public enum enum_PrintersQueuesState
        {
            None = 0,
            RequiereForPrinting = 1,
            BeenPrinting = 2,
            PrintedFinishedOK = 3,
            PrintedFinishedNok = 4  // Something happends
        }


        public enum enum_CrudOperation
        {
            RecordAdded = 1,
            RecordUpdated = 2,
            RecordDeleted = 3
        }

        public enum enum_PrinterCommunicationChannel
        {
            [Display(Name = "None")]
            none = 0,
            [Display(Name = "RS-232")]
            RS232 = 1,
            [Display(Name = "Ethernet IP")]
            EthernetIp = 2
        }

        public enum enum_WarehouseType
        {
            WithLocations = 0,
            WithoutLocations = 1,
        }
        

        /// <summary>
        /// Identifica el algoritmo que se usa para el consecutivo de las localizaciones de un Warehouse.
        /// </summary>
        public enum enum_WarehouseLocationAlgorithm
        {
            Standard = 0
        }

        public enum enum_WarehouseLocationLocationType
        {
            /// <summary>
            /// Default se refiere a que tocas las localizaciones son iguales.
            /// Posteriormente se pueden añadir otras. Por ahora (4jun2024 no es necesario)
            /// </summary>
            Default = 0
        }

        public enum enum_LabelState
        {
            Created = 0,
            /// <summary>
            /// Significa que este label fue cancelado. Distinto a eliminado.
            /// </summary>
            Canceled = 1
        }

        public enum enum_PrintingState
        {
            [Description("El label se ha creado")]
            LabelCreated = 0,
            [Description("Label se imprimió")]
            LabelPrinted = 1,
            [Description("Cuando quien maneje la impresion desde la cola, lo este imprimiendo")]
            LabelBeenPrinted = 2,
            [Description("Cuando se dejo en la cola de impresion")]
            LabelInPrintingQueue = 3,
            [Description("El ultimo intento de Impresion fallo")]
            LabelPrintingError = 4,
            [Description("Label tiene algun problema, no seguir intentando imprimirlo")]
            LabelPrintNotPossible = 5
        }

        /// <summary>
        /// State in pharmaweigh
        /// </summary>
        public enum enum_PharmaweighOrderState
        {
            Open = 0,
            Closed = 5
        }

        public enum enum_ContainerMovementType
        {
            None = 0,
            ContainerAndLabelCreated = 1,
            ContainerToLocation = 2,
            ContainerToZone = 3,
            ContainerDeleted = 4,
        }

        public enum enum_LabelMovementType
        {
            LabelCreated = 1,
            LabelSendToPrintQueue = 2,
            LabelPrinted = 3,
            LabelReprinted = 4,
            LabelPrintingError = 5,
            LabelDeleted = 6
        }

        /// <summary>
        /// Estados de una order en PW Warehose
        /// </summary>
        public enum enum_PWOrderState
        {

            [Description("ENUM_ORDERSTATECREATE")]
            CreatedFromPW = 0,
            [Description("ENUM_ORDERSTATEPROCESSING")]
            InProcess = 1,
            /// <summary>
            /// Ya finalizó el proceso de esta orden 
            /// </summary>
            [Description("ENUM_ORDERSTATEFINISHED")]
            ProcessFinished = 2,
            [Description("ENUM_ORDERSTATEUNKNOWN")]
            Unknown = 3
        }

        public enum enum_OrderType
        {
            Production = 0
        }

        /// <summary>
        /// Para uso futuro. <br></br>
        /// Al 20-jun-2024 solo se maneja containers con un solo item.
        /// Por eso las caracteristicas de ese producto se va a guardar en el mismo container, orden, producto, lote.
        /// </summary>
        public enum enum_ContainerType
        {
            ContainerOfOneProductOnly = 0
        }


        public enum enum_ContainerState
        {
            /// <summary>
            /// Se esta manejando este container
            /// </summary>
            InProcess = 0,
            /// <summary>
            /// Ya no se le da manejo
            /// </summary>
            OutOfProcess
        }

        public enum enum_BarCodeType
        {
            /// <summary>
            /// Se trata de un código bien formateado en EAN128
            /// </summary>
            WellFormatedEan128 = 0,
            /// <summary>
            /// No esta bien formateado pero usa los Applications Identifiers. Para leerlo se necesita un diccionario que diga 
            /// donde esta cada AI, donde inicia y que longitud leer.
            /// </summary>
            FixedPositionsEan128
        }

        public enum enum_ProductState
        {
            CreatedFromPW = 0,
            UserCreated = 1
        }

       

        public enum enum_GeneralLogCategories
        {
            PW_Interfase = 1,
            OrderCreation = 2,
            WarehouseCreation = 3,
            WarehouseUpdate = 4,
            LocationsAdded = 5,
            Other = 0
        }

        public enum enum_WarehouseProductRestrictionState
        {
            Active = 0,
            Inactive = 1
        }
    }
}

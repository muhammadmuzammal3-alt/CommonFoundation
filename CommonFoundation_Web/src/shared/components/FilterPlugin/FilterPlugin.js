/* eslint-disable jsx-a11y/no-static-element-interactions */
/* eslint-disable jsx-a11y/click-events-have-key-events */
/* eslint-disable no-param-reassign */
/* eslint-disable no-unused-vars */
import React, { useRef, useState, useEffect } from "react";
import Select from "react-select";
import { connect } from "react-redux";
import { useTranslation } from "react-i18next";
import { Badge, Button, Card, ButtonGroup } from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import {
  filterTypesConstant,
  filterTypesOPTIONSConstant,
} from "../../../constants";
import { getCustomStyles } from "./customDropdownStyles";
import { systemActions } from "../../../redux/actions";
import SelectableTree from "../SelectableTree/SelectableTree";
import DragableModal from "../DragableModal/DragableModal";
import { severity, message_type } from "../../sharedData";
import { Base64, preDefineDateCalculation } from "./FilterUtility";
import FilterButton from "./FilterButton";

let currentIndex = null;

const FilterPlugin = (props) => {
  const { t } = useTranslation("common");

  const formEl = useRef();
  const [selectableTree, setSelectableTree] = useState([...props.treeData]);
  const [selectedNodes, setSelectedNodes] = useState([]);
  const [filterData, setFilterData] = useState({});
  const [selectedValue, setSelectedValue] = useState([]);

  useEffect(() => {
    setSelectableTree([...props.treeData]);
    //eslint-disable-next-line
  }, [props.treeData]);

  const [treeModal, setTreeModal] = useState(false);
  const treeModeltoggle = (flag) => {
    setTreeModal(!treeModal); //Used to toggle Modal.
  };

  const [filterInputList, setFilterInputList] = useState([
    {
      field: "",
      value: "",
      operator: "",
      relationalExpression: "",
      relationalData: [],
      relationValues: [],
      type: filterTypesConstant.TEXT,
      relational: filterTypesConstant.NONRELATIONAL,
      dateType: "",
    },
  ]);
  const [isSelectableDropdownValid, setIsSelectableDropdownValid] =
    useState(true);

  const relationalDataCollection = {
    user_types: props.UserTypes,
    user_group: props.userGroups,
    organizations: props.Organizations,
    machine_models: props.machineModels,
    machine_families: props.MachineFamilies,
    peripherals_types: props.PeripheralsTypes,
    organization_types: props.OrganizationTypes,
    machine_configuration: props.MachineConfigurations,
    global_category: props.allGlobalCategories,
    catalogue_name: props.catalogueConfiguration,
    global_messages_color: props.allColours.filter((x) => x.colourB !== ""),
    catalogue_configuration: props.catalogueConfiguration,
    holiday_profiles: props.allHolidayProfiles,
    locations: props.allLocation,
    working_schedules: props.allWorkingSchedules,
    machines: props.allMachines,
    global_messages_severity: severity,
    global_messages_message_type: message_type,
    service_points_inactivation_reason: props.allInactivationReasons,
    tc_service_inactivation_reason: props.allInactivationReasons,
    organizations_date_format: props.allDateFormats,
    organizations_thousands_separator: props.allThousandSeparator,
    organizations_decimal_separator: props.allThousandSeparator,
    screenName: props.allScreens,
    downtime_category: props.allDowntimeMessagesList,
    catalogue_message_configuration_allow_duplicate_message:
      props.allAllowDuplicateMessage,
    service_groups: props.allServiceGroups,
    contacts_contact_type: props.allContactTypes,
    alerts_templates_channel: props.allCommunicationChannel,
    alerts_history_channel: props.allCommunicationChannel,
    alerts_history_message_trigger: props.globalMessages,
    alerts_history_type: props.allAlertTypes,
    alerts_history_status: props.allStatus,
    vendors_manufactured_by: props.allVendors,
  };

  const handleRelationalExpression = (options, index) => {
    if (options?.length === 0) {
      const list = [...filterInputList];
      list[index].relationValues = options;
      if (list[index].relationValues === null) {
        list[index].relationValues = [];
      }
      setFilterInputList(list);
      return filterInputList;
    }

    if (options?.length > 0) {
      let expression = "";
      // eslint-disable-next-line no-restricted-syntax
      for (const opt of options) {
        if (expression !== "") expression = `${expression} || `;

        expression += `${opt.field} == "${opt.value}"`;
      }
      expression = `(${expression})`;

      const list = [...filterInputList];
      list[index].relationalExpression = expression;
      list[index].relationValues = options;
      setFilterInputList(list);
    }
    return filterInputList;
  };

  const clearSelection = () => {
    props.toggleEverythingSelected(false);
    props.allRowsCheckBoxToggler(false);
  };

  const findHeader = (key) =>
    t(props.headers.find((val) => val.accessor === key).Header);

  const ucFirst = (str) => {
    switch (str) {
      case filterTypesOPTIONSConstant.CONTAINS:
        return "contains";
      case filterTypesOPTIONSConstant.NOTCONTAINS:
        return "not containing";
      case filterTypesOPTIONSConstant.EQUALS:
        return "equal to";
      case filterTypesOPTIONSConstant.NOTEQUALS:
        return "not equal to";
      case filterTypesOPTIONSConstant.SMALLER:
        return "smaller than";
      case filterTypesOPTIONSConstant.SMALLEREQUAL:
        return "smaller than or equal to";
      case filterTypesOPTIONSConstant.NOTSMALLER:
        return "not smaller than";
      case filterTypesOPTIONSConstant.GREATER:
        return "greater than";
      case filterTypesOPTIONSConstant.GREATEREQUAL:
        return "greater than or equal to";
      case filterTypesOPTIONSConstant.TODAY:
        return "Today";
      case filterTypesOPTIONSConstant.YESTERDAY:
        return "Yesterday";
      case filterTypesOPTIONSConstant.CURRENT_WEEK:
        return "Current Week";
      case filterTypesOPTIONSConstant.PREVIOUS_WEEK:
        return "Previous Week";
      case filterTypesOPTIONSConstant.CURRENT_MONTH:
        return "Current Month";
      case filterTypesOPTIONSConstant.PREVIOUS_MONTH:
        return "Previous Month";
      case filterTypesOPTIONSConstant.CURRENT_YEAR:
        return "Current Year";
      case filterTypesOPTIONSConstant.PREVIOUS_YEAR:
        return "Previous Year";
      default:
    }
    const firstLetter = str.substr(0, 1);
    return firstLetter.toUpperCase() + str.substr(1).toLowerCase();
  };

  // This function will return a string that
  // will be exported and also displayed with any search result
  const createSearchKeyword = (filters) => {
    let f = "";
    filters.forEach((filter, index) => {
      if (filter.type === filterTypesConstant.BOOLEAN) {
        f += `${findHeader(filter.field)} `;
        f +=
          filter.value === "true"
            ? '"Yes"'
            : filter.value === "-1"
            ? `"Show all"`
            : '"No"';
      } else if (filter.type === filterTypesConstant.BIT) {
        f += `${findHeader(filter.field)} `;
        f += filter.value === "1" ? '"Yes"' : '"No"';
      } else if (
        filter.relational === filterTypesConstant.RELATIONAL &&
        filter.relationValues !== null
      ) {
        f += `${findHeader(filter.field)} contains `;
        f += `"${filter.relationValues.map((value) => t(value.value))}"`;
      } else if (filter.type === filterTypesConstant.MODAL) {
        f += `${filter.relationalExpression}`;
      } else if (filter.type === filterTypesConstant.DROPDOWN_FILTERDATA) {
        f += `${filter.relationalExpression}`;
      } else {
        f += findHeader(filter.field);
        f += ` ${ucFirst(filter.operator)} `;
        if (filter.dateType !== filterTypesConstant.PREDEFINE_DATE)
          // eslint-disable-next-line no-useless-concat
          f += " " + `"${filter.value}"`;
      }
      f += index !== filters.length - 1 ? " and " : "";
    });
    props.setFilterBanner(f);
  };

  const selectableDropdownValidation = () => {
    let classIndex = 0;
    for (let index = 0; index < filterInputList.length; index++) {
      if (
        filterInputList[index].relational === filterTypesConstant.RELATIONAL ||
        filterInputList[index].type === filterTypesConstant.DROPDOWN_FILTERDATA
      ) {
        if (
          filterInputList[index].type ===
          filterTypesConstant.DROPDOWN_FILTERDATA
            ? selectedValue.length === 0
            : filterInputList[index].relationValues.length === 0
        ) {
          let getClass =
            document.getElementsByClassName("css-p4iasq-control")[classIndex];
          if (getClass) {
            getClass.style.setProperty("border-color", "#dc3545", "important");
            setIsSelectableDropdownValid(false);
          }
          classIndex++;
        } else if (filterInputList[index].relationValues.length > 0) {
          classIndex++;
        }
      }
    }
  };

  const removeValidation = () => {
    for (let i = 0; i < filterInputList.length; i++) {
      if (
        (filterInputList[i].relational === filterTypesConstant.RELATIONAL ||
          filterInputList[i].type ===
            filterTypesConstant.DROPDOWN_FILTERDATA) &&
        filterInputList[i].relationValues.length >= 0
      ) {
        let getClass = document.getElementsByClassName("css-rwbyzc-control")[i];
        if (getClass === undefined) {
          for (let i = 0; i < filterInputList.length; i++) {
            getClass = document.getElementsByClassName("css-p4iasq-control")[i];
            if (getClass && getClass.textContent !== "Select...") {
              getClass.style.removeProperty("border-color");
            }
          }
        }
        if (getClass) {
          getClass.style.removeProperty("border-color");
          setIsSelectableDropdownValid(true);
        }
      }
    }
  };

  // function to handle form submission
  const handleSubmit = (event, values, errors) => {
    if (!isSelectableDropdownValid) {
      return;
    }

    if (
      filterInputList.some(
        (item) =>
          item.type === filterTypesConstant.MODAL && selectedNodes.length < 1
      )
    ) {
      return;
    }

    if (
      filterInputList.some(
        (item) =>
          item.type === filterTypesConstant.DROPDOWN_FILTERDATA &&
          selectedValue.length < 1
      )
    ) {
      return;
    }

    clearSelection();
    let parseFilterArr = filterInputList.reduce(
      (combineValue, obj, currentIndex, arr) => {
        let { value } = obj;

        if (
          obj.type === filterTypesConstant.DATE &&
          obj.dateType === filterTypesConstant.CUSTOM_DATE
        ) {
          value = new Date(obj.value);
          value.setHours(0, 0, 0, 0);
          value = value.getTime() / 1000;
        }
        if (obj.relational === filterTypesConstant.RELATIONAL) {
          combineValue += obj.relationalExpression;
        } else if (
          obj.type === filterTypesConstant.DATE &&
          obj.dateType === filterTypesConstant.PREDEFINE_DATE
        ) {
          let date = preDefineDateCalculation(obj);
          combineValue += date;
        } else if (obj.operator === filterTypesOPTIONSConstant.EQUALS) {
          if (obj.type === filterTypesConstant.NUMERIC) {
            combineValue += `${obj.field} == ${+value}`;
          } else if (obj.type === filterTypesConstant.DATE) {
            const nextDay = new Date(obj.value);
            nextDay.setDate(nextDay.getDate() + 1);
            nextDay.setHours(0, 0, 0, 0);

            combineValue += `${obj.field} >= ${+value} && ${obj.field} < ${+(
              nextDay.getTime() / 1000
            )}`;
          } else {
            // eslint-disable-next-line
            if (obj.type === filterTypesConstant.BOOLEAN && obj.value == -1) {
              combineValue += `(${obj.field} == ${!!1} || ${
                obj.field
              } == ${!!0})`;
            } else {
              combineValue += `${obj.field} == "${value}"`;
            }
          }
        } else if (obj.operator === filterTypesOPTIONSConstant.NOTEQUALS) {
          if (obj.type === filterTypesConstant.NUMERIC) {
            combineValue += `${obj.field} != ${+value}`;
          } else if (obj.type === filterTypesConstant.DATE) {
            const nextDay = new Date(obj.value);
            nextDay.setDate(nextDay.getDate() + 1);
            nextDay.setHours(0, 0, 0, 0);

            combineValue += `${obj.field} != ${+value}`;
          } else {
            combineValue += `${obj.field} != "${value}"`;
          }
        } else if (obj.operator === filterTypesOPTIONSConstant.GREATER) {
          if (obj.type === filterTypesConstant.DATE) {
            let nextDay = new Date(obj.value);
            nextDay.setDate(nextDay.getDate() + 1);
            nextDay.setHours(0, 0, 0, 0);

            nextDay = nextDay.getTime() / 1000;
            combineValue += `${obj.field} >= ${+nextDay}`;
          } else {
            combineValue += `${obj.field} > ${+value}`;
          }
        } else if (obj.operator === filterTypesOPTIONSConstant.SMALLER) {
          combineValue += `${obj.field} < ${+value}`;
        } else if (obj.operator === filterTypesOPTIONSConstant.SMALLEREQUAL) {
          if (obj.type === filterTypesConstant.DATE) {
            let nextDay = new Date(obj.value);
            nextDay.setDate(nextDay.getDate() + 1);
            nextDay.setHours(0, 0, 0, 0);

            nextDay = nextDay.getTime() / 1000;
            combineValue += `${obj.field} <= ${+nextDay}`;
          } else {
            combineValue += `${obj.field} <= ${+value}`;
          }
        } else if (obj.operator === filterTypesOPTIONSConstant.GREATEREQUAL) {
          combineValue += `${obj.field} >= ${+value}`;
        } else if (obj.operator === filterTypesOPTIONSConstant.CONTAINS) {
          combineValue += `${obj.field}.Contains("${value}")`;
        } else if (obj.operator === filterTypesOPTIONSConstant.NOTCONTAINS) {
          combineValue += `!${obj.field}.Contains("${value}")`;
        } else {
          return combineValue;
        }

        if (
          currentIndex !== arr.length - 1 &&
          obj.type !== filterTypesConstant.MODAL
        ) {
          combineValue = `(${combineValue})`;
          combineValue += "&&";
        }
        return combineValue;
      },
      ""
    );

    if (parseFilterArr.slice(-2) === "&&") {
      parseFilterArr = parseFilterArr.slice(0, -2);
    }
    if (!props.insideModal) createSearchKeyword(filterInputList);
    const decodedFilterExpression = Base64.encode(parseFilterArr);
    const decodedFilterData = Base64.encode(JSON.stringify(filterData));
    props.filter(decodedFilterExpression, decodedFilterData);
  };

  useEffect(() => {
    if (props.clearFilter) {
      setFilterInputList([
        {
          field: "",
          value: "",
          operator: "",
          type: filterTypesConstant.TEXT,
          dateType: "",
        },
      ]);
      props.filter(null);
      setSelectedNodes([]);
      setSelectedValue([]);
      setFilterData({});
      props.setFilterBanner("");
      formEl.current.reset();
    }
    props.clearFilterBanner(false);
    // eslint-disable-next-line
  }, [props.clearFilter]);

  // handle click event of the Remove button
  const handleRemoveClick = (index) => {
    const list = [...filterInputList];

    if (list[index].type === filterTypesConstant.MODAL) {
      setSelectedNodes([]);
      setFilterData({});
    }
    if (list[index].type === filterTypesConstant.DROPDOWN_FILTERDATA) {
      setSelectedValue([]);
      setFilterData({});
    }

    list.splice(index, 1);
    setFilterInputList(list);
  };

  // handle click event of the Add button
  const handleAddClick = () => {
    setFilterInputList([
      ...filterInputList,
      {
        value: "",
        relationalData: [],
        field: "",
        operator: "",
        relationalExpression: "",
        relationValues: [],
        type: filterTypesConstant.TEXT,
        relational: filterTypesConstant.NONRELATIONAL,
        dateType: "",
      },
    ]);
  };

  // handle input change
  const handleValueChange = (e, index) => {
    const { value } = e.target;
    const list = [...filterInputList];
    list[index].value = value;
    setFilterInputList(list);
  };

  // handle field change
  const handleFieldChange = (e, index) => {
    const { value } = e.target;
    const list = [...filterInputList];

    if (list[index].type === filterTypesConstant.MODAL) {
      setSelectedNodes([]);
      setFilterData({});
    }
    if (list[index].type === filterTypesConstant.DROPDOWN_FILTERDATA) {
      setSelectedValue([]);
      setFilterData({});
    }

    list[index].field = value;
    list[index].value = "";
    list[index].operator = "";
    list[index].relationValues = [];

    setFilterInputList(list);

    const item = props.headers.find((f) => f.accessor === value);
    if (item) {
      if (item.type === filterTypesConstant.BOOLEAN) {
        list[index].operator = filterTypesOPTIONSConstant.EQUALS;
      }
      if (item.type === filterTypesConstant.BIT) {
        list[index].operator = filterTypesOPTIONSConstant.EQUALS;
      }
      if (item.type === filterTypesConstant.DROPDOWN) {
        list[index].operator = filterTypesOPTIONSConstant.EQUALS;
      }
      list[index].type = item.type;
      list[index].relational = item.relational;
      if (
        item.relational === filterTypesConstant.RELATIONAL ||
        list[index].type === filterTypesConstant.DROPDOWN_FILTERDATA
      ) {
        list[index].relationalData = relationalDataCollection[item.Header];
      }
    }

    setFilterInputList(list);
  };

  // handle type change
  const handleTypeChange = (e, index) => {
    const { value } = e.target;
    const list = [...filterInputList];
    list[index].operator = value;
    let options = [
      "EQUALS",
      "NOTEQUALS",
      "NOTCONTAINS",
      "CONTAINS",
      "SMALLER",
      "GREATER",
      "GREATEREQUAL",
      "SMALLEREQUAL",
    ];
    if (options.some((x) => x === value))
      list[index].dateType = filterTypesConstant.CUSTOM_DATE;
    else list[index].dateType = filterTypesConstant.PREDEFINE_DATE;

    setFilterInputList(list);
  };

  // handle type change
  const handleModalValueBanner = (newValues, index) => {
    let f = "";
    const list = [...filterInputList];

    f += `${findHeader(list[index].field)} contains `;
    // eslint-disable-next-line
    newValues.map((node, index) => {
      f = f + `${t(node.description)}`;
      f = newValues.length - 1 !== index ? f + `,` : f;
    });

    list[index].relationalExpression = f;
    setFilterInputList(list);
  };

  // handle type change
  const handleSelectedValueBanner = (values, index) => {
    let f = "";
    const list = [...filterInputList];
    f += `${t(list[index].field)} contains `;
    // eslint-disable-next-line
    values.map((x, index) => {
      f = f + `${x.name}`;
      f = values.length - 1 !== index ? f + `,` : f;
    });

    list[index].relationalExpression = f;
    setFilterInputList(list);
  };

  useEffect(() => {
    if (selectedValue.length > 0) {
      var selectedIds = [];
      selectedValue.forEach((row) => {
        selectedIds = [...selectedIds, row.id];
      });
      setFilterData({ ids: selectedIds });
    }
  }, [selectedValue]);

  return (
    <React.Fragment>
      <div className="role-card m-2">
        <Card body outline color="secondary" className="filter-boxShadow">
          <AvForm className="form" ref={formEl} onValidSubmit={handleSubmit}>
            {filterInputList.map((x, i) => (
              <div className="row mb-1" key={i}>
                {filterInputList.length > 1 ? (
                  <div className="col-md-3 col-12 my-2 p-0 px-0 d-block d-md-none">
                    <span
                      onClick={() => {
                        handleRemoveClick(i);
                      }}
                      className="text-danger del-icon float-right d-flex pr-2 mt-1"
                    >
                      <i className="fa fa-times-circle" />
                    </span>
                  </div>
                ) : (
                  ""
                )}

                <div className="col-md-4 col-sm-4 col-12">
                  <AvField
                    type="select"
                    name={`field${i}`}
                    value={filterInputList[i].field}
                    required
                    onChange={(e) => handleFieldChange(e, i)}
                    className="react-select theme-light react-select__control filter-dropdown-height bg-img-none"
                  >
                    <option value="" disabled>
                      {t("select")}
                    </option>
                    {props.headers.map((f) => (
                      <option
                        key={f.accessor}
                        value={f.filterKey ? f.filterKey : f.accessor}
                      >
                        {t(f.Header)}
                      </option>
                    ))}
                  </AvField>
                </div>

                {filterInputList[i].relational ===
                  filterTypesConstant.RELATIONAL ||
                filterInputList[i].type === filterTypesConstant.BOOLEAN ||
                filterInputList[i].type === filterTypesConstant.BIT ||
                filterInputList[i].type === filterTypesConstant.DROPDOWN ||
                filterInputList[i].type === filterTypesConstant.COLOR ||
                filterInputList[i].type === filterTypesConstant.MODAL ||
                filterInputList[i].type ===
                  filterTypesConstant.DROPDOWN_FILTERDATA ? (
                  ""
                ) : (
                  <div className="col-md-3 col-sm-3 col-12">
                    <AvField
                      type="select"
                      name={`type${i}`}
                      value={filterInputList[i].operator}
                      required
                      onChange={(e) => handleTypeChange(e, i)}
                      className="react-select theme-light react-select__control filter-dropdown-height bg-img-none"
                    >
                      <option value="">{t("select")}</option>

                      <option value={filterTypesOPTIONSConstant.EQUALS}>
                        {t(filterTypesOPTIONSConstant.EQUALS)}
                      </option>
                      <option value={filterTypesOPTIONSConstant.NOTEQUALS}>
                        {t(filterTypesOPTIONSConstant.NOTEQUALS)}
                      </option>
                      {filterInputList[i].type === filterTypesConstant.TEXT ? (
                        <>
                          <option value={filterTypesOPTIONSConstant.CONTAINS}>
                            {t(filterTypesOPTIONSConstant.CONTAINS)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.NOTCONTAINS}
                          >
                            {t(filterTypesOPTIONSConstant.NOTCONTAINS)}
                          </option>
                        </>
                      ) : (
                        ""
                      )}
                      {filterInputList[i].type ===
                        filterTypesConstant.NUMERIC ||
                      filterInputList[i].type === filterTypesConstant.DATE ? (
                        <>
                          <option value={filterTypesOPTIONSConstant.GREATER}>
                            {t(filterTypesOPTIONSConstant.GREATER)}
                          </option>
                          <option value={filterTypesOPTIONSConstant.SMALLER}>
                            {t(filterTypesOPTIONSConstant.SMALLER)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.SMALLEREQUAL}
                          >
                            {t(filterTypesOPTIONSConstant.SMALLEREQUAL)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.GREATEREQUAL}
                          >
                            {t(filterTypesOPTIONSConstant.GREATEREQUAL)}
                          </option>
                        </>
                      ) : (
                        ""
                      )}
                      {filterInputList[i].type === filterTypesConstant.DATE ? (
                        <>
                          <option value={filterTypesOPTIONSConstant.TODAY}>
                            {t(filterTypesOPTIONSConstant.TODAY)}
                          </option>
                          <option value={filterTypesOPTIONSConstant.YESTERDAY}>
                            {t(filterTypesOPTIONSConstant.YESTERDAY)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.CURRENT_WEEK}
                          >
                            {t(filterTypesOPTIONSConstant.CURRENT_WEEK)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.PREVIOUS_WEEK}
                          >
                            {t(filterTypesOPTIONSConstant.PREVIOUS_WEEK)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.CURRENT_MONTH}
                          >
                            {t(filterTypesOPTIONSConstant.CURRENT_MONTH)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.PREVIOUS_MONTH}
                          >
                            {t(filterTypesOPTIONSConstant.PREVIOUS_MONTH)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.CURRENT_YEAR}
                          >
                            {t(filterTypesOPTIONSConstant.CURRENT_YEAR)}
                          </option>
                          <option
                            value={filterTypesOPTIONSConstant.PREVIOUS_YEAR}
                          >
                            {t(filterTypesOPTIONSConstant.PREVIOUS_YEAR)}
                          </option>
                        </>
                      ) : (
                        ""
                      )}
                    </AvField>
                  </div>
                )}

                {filterInputList[i].relational ===
                  filterTypesConstant.RELATIONAL &&
                filterInputList[i].type !== filterTypesConstant.COLOR ? (
                  <div className="col-md-6 col-sm-6 col-12">
                    <Select
                      menuPortalTarget={document.body}
                      menuPosition={"fixed"}
                      styles={getCustomStyles(i)}
                      isMulti
                      options={filterInputList[i].relationalData.map((f) => ({
                        id: f.id,
                        field: filterInputList[i].field,
                        value:
                          f.name ||
                          f.description ||
                          f.serialNumber ||
                          f.format ||
                          f.screenName ||
                          f.shortDescription,
                        label:
                          f.codeAndName !== undefined
                            ? f.codeAndName
                                .split(",")
                                .map((item) => t(item.trim()))
                                .join(", ")
                            : f.codeAndName ||
                              f.name ||
                              f.description ||
                              f.serialNumber ||
                              f.format ||
                              f.screenName ||
                              f.shortDescription,
                      }))}
                      value={filterInputList[i].relationValues}
                      getOptionLabel={(j) => t(j.label)}
                      getOptionValue={(k) => k.value}
                      className="selectStyle"
                      classNamePrefix=""
                      onChange={(selectedOptions) => {
                        removeValidation();
                        handleRelationalExpression(selectedOptions, i);
                      }}
                    />
                  </div>
                ) : (
                  <>
                    {(() => {
                      switch (filterInputList[i].type) {
                        case filterTypesConstant.NUMERIC:
                          return (
                            <div className="col-md-3 col-sm-3 col-12">
                              <AvField
                                type="number"
                                name={`value${i}`}
                                value={filterInputList[i].value}
                                onChange={(e) => handleValueChange(e, i)}
                                className="filter-dropdown-height"
                                required
                              />
                            </div>
                          );
                        case filterTypesConstant.TEXT:
                          return (
                            <div className="col-md-3 col-sm-3 col-12">
                              <AvField
                                type="text"
                                name={`value${i}`}
                                value={filterInputList[i].value}
                                className="filter-dropdown-height"
                                onChange={(e) => handleValueChange(e, i)}
                                required
                              />
                            </div>
                          );
                        case filterTypesConstant.DATE:
                          return "";
                        case filterTypesConstant.BOOLEAN:
                          return (
                            <div className="col-md-3 col-sm-3 col-12">
                              <AvField
                                type="select"
                                name={`value${i}`}
                                value={filterInputList[i].value}
                                onChange={(e) => handleValueChange(e, i)}
                                required
                                className="filter-dropdown-height react-select
                                theme-light react-select__control filter-dropdown-height bg-img-none"
                              >
                                <option value="" disabled>
                                  {t("select")}
                                </option>
                                <option value={!!1}>{t("yes")}</option>
                                <option value={!!0}>{t("no")}</option>
                                <option value={-1}>{t("show_all")}</option>
                              </AvField>
                            </div>
                          );
                        case filterTypesConstant.BIT:
                          return (
                            <div className="col-md-3 col-sm-3 col-12">
                              <AvField
                                type="select"
                                name={`value${i}`}
                                value={filterInputList[i].value}
                                onChange={(e) => handleValueChange(e, i)}
                                required
                                className="filter-dropdown-height react-select
                                theme-light react-select__control filter-dropdown-height bg-img-none"
                              >
                                <option value="" disabled>
                                  {t("select")}
                                </option>
                                <option value={1}>{t("yes")}</option>
                                <option value={0}>{t("no")}</option>
                              </AvField>
                            </div>
                          );
                        case filterTypesConstant.DROPDOWN:
                          return (
                            <div className="col-md-3 col-sm-3 col-12">
                              <AvField
                                type="select"
                                name={`value${i}`}
                                value={filterInputList[i].value}
                                onChange={(e) => handleValueChange(e, i)}
                                required
                                className="filter-dropdown-height react-select
                                theme-light react-select__control bg-img-none"
                              >
                                <option value="" disabled>
                                  {t("select")}
                                </option>
                                {props.headers.map((f) =>
                                  filterInputList[i].field === f.accessor
                                    ? f.option.map((opt) => (
                                        <option key={opt.id} value={opt.value}>
                                          {t(opt.label)}
                                        </option>
                                      ))
                                    : ""
                                )}
                              </AvField>
                            </div>
                          );
                        case filterTypesConstant.COLOR:
                          return (
                            <div className="col-md-6 col-sm-6 col-12">
                              <Select
                                styles={getCustomStyles(i)}
                                isMulti
                                options={filterInputList[i].relationalData.map(
                                  (f) => ({
                                    id: f.id,
                                    field: filterInputList[i].field,
                                    value: f.colourB,
                                    label: f.colourB,
                                  })
                                )}
                                value={filterInputList[i].relationValues}
                                getOptionLabel={(j) => (
                                  <Badge
                                    style={{
                                      backgroundColor: `#${j.label}`,
                                      width: "50px",
                                      height: "10px",
                                    }}
                                  >
                                    <span></span>
                                  </Badge>
                                )}
                                getOptionValue={(k) => k.value}
                                className="selectStyle"
                                classNamePrefix=""
                                onChange={(selectedOptions) => {
                                  removeValidation();
                                  handleRelationalExpression(
                                    selectedOptions,
                                    i
                                  );
                                }}
                              />
                            </div>
                          );
                        case filterTypesConstant.MODAL:
                          return (
                            <div className="col-md-6 col-sm-6 col-12">
                              <Select
                                styles={getCustomStyles(i)}
                                isMulti
                                options={[]}
                                noOptionsMessage={() => null}
                                value={selectedNodes}
                                getOptionLabel={(j) => t(j.description)}
                                getOptionValue={(k) => k.id}
                                className="selectStyle"
                                classNamePrefix=""
                                placeholder={t("select")}
                                onMenuOpen={() => {
                                  treeModeltoggle(true);
                                  currentIndex = i;
                                }}
                                onChange={(newValues) => {
                                  if (newValues === null) {
                                    setSelectedNodes([]);
                                    setFilterData({});
                                    handleModalValueBanner([], i);
                                  } else {
                                    var selectedIds = [];
                                    newValues.forEach((row) => {
                                      selectedIds = [...selectedIds, row.id];
                                    });

                                    setFilterData({ ids: selectedIds });
                                    setSelectedNodes(newValues);
                                    handleModalValueBanner(newValues, i);
                                  }
                                }}
                              />
                            </div>
                          );
                        case filterTypesConstant.DROPDOWN_FILTERDATA:
                          return (
                            <div className="col-md-6 col-sm-6 col-12">
                              <Select
                                styles={getCustomStyles(i)}
                                isMulti
                                options={filterInputList[i].relationalData}
                                value={selectedValue}
                                getOptionLabel={(j) => j.name}
                                getOptionValue={(k) => k.id}
                                className="selectStyle"
                                classNamePrefix=""
                                placeholder={t("select")}
                                onChange={(values) => {
                                  if (values === null) {
                                    setSelectedValue([]);
                                    setFilterData({});
                                    handleSelectedValueBanner([], i);
                                  } else {
                                    setSelectedValue(values);
                                    handleSelectedValueBanner(values, i);
                                  }
                                  removeValidation();
                                }}
                              />
                            </div>
                          );
                        default:
                          return (
                            <div className="col-md-3 col-sm-3 col-12">
                              <AvField
                                type="text"
                                name={`value${i}`}
                                value={filterInputList[i].value}
                                className="filter-dropdown-height"
                                onChange={(e) => handleValueChange(e, i)}
                                required
                              />
                            </div>
                          );
                      }
                    })()}
                  </>
                )}
                {filterInputList[i].dateType ===
                  filterTypesConstant.CUSTOM_DATE &&
                filterInputList[i].type === filterTypesConstant.DATE ? (
                  <div className="col-md-3 col-sm-3 col-12">
                    <AvField
                      type="date"
                      name={`value${i}`}
                      value={filterInputList[i].value}
                      className="filter-dropdown-height"
                      onChange={(e) => handleValueChange(e, i)}
                      required
                    />
                  </div>
                ) : (
                  ""
                )}
                <div className="col-md-2 col-sm-2 col-12 pt-2">
                  {filterInputList.length > 1 ? (
                    <span
                      onClick={() => {
                        handleRemoveClick(i);
                      }}
                      className="text-danger del-icon d-md-inline d-none "
                    >
                      <i className="fa fa-minus-circle" aria-hidden="true" />
                    </span>
                  ) : (
                    ""
                  )}
                  {i === filterInputList.length - 1 ? (
                    <span
                      onClick={handleAddClick}
                      className="text-custom hover-custom del-icon mx-2"
                    >
                      <i className="fa fa-plus-circle" aria-hidden="true" />
                    </span>
                  ) : (
                    ""
                  )}
                </div>
                {filterInputList[i].relational ===
                  filterTypesConstant.RELATIONAL ||
                filterInputList[i].type === filterTypesConstant.BOOLEAN ? (
                  <div className="col-md-3 col-sm-3 col-12" />
                ) : (
                  ""
                )}
              </div>
            ))}

            <div className="row">
              <div className="col-4 col-md-2" />
              <div className="col-8 col-md-10 p-0">
                <FilterButton
                  selectableDropdownValidation={() =>
                    selectableDropdownValidation()
                  }
                  clearSelection={() => clearSelection()}
                  setFilterInputList={() =>
                    setFilterInputList([
                      {
                        field: "",
                        value: "",
                        operator: "",
                        type: filterTypesConstant.TEXT,
                      },
                    ])
                  }
                  setSelectedNodes={() => setSelectedNodes([])}
                  setSelectedServiceGroups={() => setSelectedValue([])}
                  setFilterData={() => setFilterData({})}
                  filter={() => {
                    props.filter(null);
                    formEl.current.reset();
                  }}
                  setFilterBanner={() => props.setFilterBanner("")}
                  removeValidation={() => removeValidation()}
                  rtl={props.rtl.direction}
                />
              </div>
            </div>
          </AvForm>
        </Card>
      </div>
      <DragableModal
        size="lg"
        modal={treeModal}
        classHandle="handle"
        toggle={treeModeltoggle}
        firstComponentName={""}
        firstSpinnerConstant={""}
        headerTitle={t("global_categories")}
      >
        <div className="form-height-without-tabs scrollable">
          <SelectableTree
            selectLeafsOnly={false}
            selectedNodes={selectedNodes}
            isMultiSelectionEnabled={true}
            setSelectedNodes={setSelectedNodes}
            selectableTree={[...selectableTree]}
            openAllSelectedNodeAnssestors={false}
            setSelectableTree={setSelectableTree}
          />
        </div>
        <hr />
        <Button
          type="button"
          color="success"
          className="submit-button"
          onClick={() => {
            treeModeltoggle(false);
            if (selectedNodes.length > 0) {
              var selectedIds = [];
              selectedNodes.forEach((row) => {
                selectedIds = [...selectedIds, row.id];
              });
              handleModalValueBanner(selectedNodes, currentIndex);
              setFilterData({ ids: selectedIds });
            }
          }}
        >
          {t("submit")}
        </Button>
      </DragableModal>
    </React.Fragment>
  );
};

// Mapping the component's props to the reducer's state

const mapStateToProps = (state) => ({
  rtl: state.rtl,
  clearFilter: state.system.clearFilter,
  UserTypes: state.userTypes.allUserTypes,
  UserGroups: state.userGroup.allUserGroups,
  Organizations: state.organization.allOrganizations,
  machineModels: state.machineModels.allMachineModels,
  allRowsCheckBoxToggler: state.system.allRowsToggler,
  MachineFamilies: state.machineFamilies.allMachineFamilies,
  PeripheralsTypes: state.peripheralsTypes.allPeripheralsTypes,
  OrganizationTypes: state.organizationTypes.allOrganizationTypes,
  MachineConfigurations: state.machineConfiguration.allMachineConfigurations,
  allGlobalCategories: state.globalMessagesCategories.allGlobalCategories,
  treeData: state.globalMessagesCategories.treeData,
  catalogueConfiguration:
    state.catalogueConfiguration.allCatalogueConfiguration,
  allColours: state.globalMessages.allColours,
  allHolidayProfiles: state.holidayProfiles.allHolidayProfiles,
  allLocation: state.location.allLocation,
  allWorkingSchedules: state.workingSchedules.allWorkingSchedules,
  allMachines: state.machine.allMachines,
  allServiceGroups: state.serviceGroups.allServiceGroups,
  allInactivationReasons: state.globalData.AllInactivationReasons,
  allDateFormats: state.organization.allDateFormats,
  allThousandSeparator: state.organization.allThousandSeparator,
  allScreens: state.translation.allScreens,
  allDowntimeMessagesList: state.downtimeMessagesLists.allDowntimeMessagesList,
  allAllowDuplicateMessage:
    state.catalogueMessageConfiguration.allAllowDuplicateMessage,
  allContactTypes: state.contacts.allContactTypes,
  allCommunicationChannel: state.alertTemplates.allCommunicationChannel,
  globalMessages: state.globalMessages.allGlobalMessages,
  allAlertTypes: state.alertsHistory.allAlertTypes,
  allStatus: state.alertsHistory.allStatus,
  allVendors: state.vendors.allVendors,
});
const mapDispatchToProps = (dispatch) => ({
  toggleEverythingSelected: (flag) =>
    dispatch(systemActions.toggleEverythingSelected(flag)),
  setFilterBanner: (data) => dispatch(systemActions.setFilterBanner(data)),
  clearFilterBanner: (data) => dispatch(systemActions.clearFilterBanner(data)),
});

// mapping action and store the function via props
export default connect(mapStateToProps, mapDispatchToProps)(FilterPlugin);

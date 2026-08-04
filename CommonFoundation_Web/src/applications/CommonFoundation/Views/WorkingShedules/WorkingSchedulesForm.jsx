import React, { useEffect, useState } from "react";
import { connect } from "react-redux";
import classNames123 from "classnames";
import { useTranslation } from "react-i18next";
import LoadingIcon from "mdi-react/LoadingIcon";
import Select from "react-select";
import {
  Row,
  Container,
  Col,
  TabContent,
  TabPane,
  Nav,
  NavItem,
  NavLink,
  Button,
} from "reactstrap";
import { AvForm, AvField } from "availity-reactstrap-validation";
import { workingSchedulesActions } from "../../Redux/Actions";
import { workingSchedulesConstants } from "../../Constants";
import { allSharedComponents } from "../../../../shared";
import { GENERIC_CRUD, SCREEN_ELEMENT_TYPES } from "../../../../system";
import { toast } from "react-toastify";
import { TimeGridScheduler, classes } from "react-revised-week-scheduler";
import { customToast } from "../../../../shared/utility";
import "resize-observer-polyfill/dist/ResizeObserver.global";
import "react-revised-week-scheduler/index.css";
import {
  addInvalidationClass,
  checkOnBlurValidation,
} from "../../../../shared";
import ServicePointsTab from "./Tabs/ServicePointsTab";
import ServicePointsGroupsTab from "./Tabs/ServicePointsGroupsTab";

//You can extract any shared component needed from here.
const { Protect, CustomCheckbox, FormInputWrapper } = allSharedComponents;

const { COMPONENT_NAME } = workingSchedulesConstants;
const { CREATE, UPDATE } = GENERIC_CRUD;

const originDates = [
  "2019-03-03",
  "2019-03-04",
  "2019-03-05",
  "2019-03-06",
  "2019-03-07",
  "2019-03-08",
  "2019-03-09",
];

const WorkingSchedulesForm = (props) => {
  //Used for translation of key words.
  const { t } = useTranslation("common");

  const spinner = React.useCallback(
    (type) =>
      props.spinnerActions.findIndex((f) => f === COMPONENT_NAME + type),
    [props.spinnerActions]
  );

  const [selectedOrganization, setSelectedOrganization] = useState(
    props.model.organization
  );
  const [schedule, setSchedule] = useState([]);
  const [detail, setDetail] = useState([]);
  const [activeTab, setActiveTab] = useState("generalTab");

  const toggleTab = (tab) => {
    if (activeTab !== tab) setActiveTab(tab);
  };

  const handleSubmit = (event, values) => {
    if (selectedOrganization === null) {
      customToast(t("please_select_organization"), toast.TYPE.ERROR);
      return;
    }
    if (detail.length < 1) {
      customToast(t("please_add_schedule"), toast.TYPE.ERROR);
      setActiveTab("workingScheduleInputTab");
      return;
    }
    const dataToSend = {
      organizationId: selectedOrganization.id,
      detail,
      ...values,
    };

    // update case
    if (props.model.id) {
      props.updateItem(
        props.model.id,
        { ...props.model, ...dataToSend },
        props.gridState
      );
    } else {
      props.addItem({ ...dataToSend }, props.gridState);
    }
  };

  function formatAMPM(date) {
    let hours = date.getHours();
    let minutes = date.getMinutes();
    minutes = minutes < 10 ? `0${minutes}` : minutes;
    hours = hours < 10 ? `0${hours}` : hours;
    const strTime = `${hours}:${minutes}`;
    return strTime;
  }

  useEffect(() => {
    const newDetails = [];
    schedule.forEach((item) => {
      const object = {
        dayInWeek: item[0].getDay(),
        startTime: formatAMPM(item[0]),
        endTime: formatAMPM(item[1]),
      };
      newDetails.push(object);
    });
    setDetail(newDetails);
  }, [schedule]);

  useEffect(() => {
    const array = [];
    props.model.detail.forEach((item) => {
      const originDate = originDates[item.dayInWeek];
      const startTimeString = `${originDate} ${item.startTime}`;
      const endTimeString = `${originDate} ${item.endTime}`;
      array.push([startTimeString, endTimeString]);
    });
    const defaultSchedule = array.map((range) =>
      range.map((dateString) => new Date(dateString))
    );

    setSchedule(defaultSchedule);
    //eslint-disable-next-line
  }, [props.model.detail]);

  useEffect(() => {
    if (props.model.id) {
      props.getWorkingScheduleDataById(props.model.id);
    }
    //eslint-disable-next-line
  }, []);

  return (
    <Container>
      <Row>
        <Col>
          <Nav tabs className="mb-2">
            <NavItem className="cursor_pointer">
              <NavLink
                className={classNames123({
                  active: activeTab === "generalTab",
                })}
                onClick={() => {
                  toggleTab("generalTab");
                }}
              >
                {t("general")}
              </NavLink>
            </NavItem>

            <NavItem className="cursor_pointer">
              <NavLink
                className={classNames123({
                  active: activeTab === "workingScheduleInputTab",
                })}
                onClick={() => {
                  toggleTab("workingScheduleInputTab");
                }}
              >
                {t("schedule")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classNames123({
                  active: activeTab === "servicePointsTab",
                })}
                onClick={() => {
                  toggleTab("servicePointsTab");
                }}
              >
                {t("service_points")}
              </NavLink>
            </NavItem>
            <NavItem className="cursor_pointer">
              <NavLink
                className={classNames123({
                  active: activeTab === "servicePointsGroupsTab",
                })}
                onClick={() => {
                  toggleTab("servicePointsGroupsTab");
                }}
              >
                {t("service_points_groups")}
              </NavLink>
            </NavItem>
          </Nav>
          <TabContent activeTab={activeTab}>
            <TabPane tabId="generalTab" className="form-height overflow-y">
              <div className="pt-3 ">
                <AvForm
                  id="workingScheduleForm"
                  className="form"
                  onValidSubmit={handleSubmit}
                >
                  <div className="outer-div row m-0">
                    <FormInputWrapper
                      isRequired
                      label="working_schedules_name"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_name"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="name"
                        className="input-height"
                        value={props.model.name}
                        disabled={props.model.disabled}
                        errorMessage={t("configurational_data_field")}
                        validate={{
                          required: { value: true },
                          pattern: {
                            value: /^[^!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?`~]+$/,
                          },
                        }}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired
                      label="organizations"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_organizationId"
                    >
                      <Select
                        name="organizationId"
                        options={props.organizations.allOrganizations}
                        value={selectedOrganization}
                        onBlur={(e) =>
                          checkOnBlurValidation(e, selectedOrganization, 0)
                        }
                        onChange={(e) => {
                          setSelectedOrganization(e);
                        }}
                        maxMenuHeight={200}
                        getOptionLabel={(x) => x.name}
                        getOptionValue={(x) => x.id}
                        className="react-select"
                        placeholder={t("select")}
                        classNamePrefix="react-select"
                        isDisabled={props.model.disabled}
                      />
                    </FormInputWrapper>
                    <FormInputWrapper
                      isRequired
                      label="working_schedules_code"
                      itemType={SCREEN_ELEMENT_TYPES.FIELD}
                      itemName="field_code"
                    >
                      <AvField
                        required
                        type="text"
                        maxLength="50"
                        name="code"
                        className="input-height"
                        value={props.model.code}
                        disabled={props.model.disabled}
                      />
                    </FormInputWrapper>

                    {!props.model.isActive ? (
                      <FormInputWrapper
                        label="is_active"
                        itemType={SCREEN_ELEMENT_TYPES.FIELD}
                        itemName="field_isActive"
                      >
                        <Protect>
                          <CustomCheckbox
                            className="custom-control custom-checkbox z-index"
                            name="isActive"
                            id="isActive"
                            disabled={props.model.disabled}
                            value={props.model.isActive}
                          />
                        </Protect>
                      </FormInputWrapper>
                    ) : (
                      ""
                    )}
                  </div>
                </AvForm>
              </div>
            </TabPane>
            <TabPane tabId="workingScheduleInputTab" className="form-height">
              <div className="p-2" dir="ltr">
                <TimeGridScheduler
                  classes={classes}
                  style={{ width: "100%", height: "20rem" }}
                  originDate={new Date("2019-03-03")}
                  schedule={schedule}
                  onChange={setSchedule}
                  verticalPrecision={15}
                  visualGridVerticalPrecision={120}
                />
              </div>
            </TabPane>
            <TabPane tabId="servicePointsTab">
              <div className="form-height scrollable">
                <ServicePointsTab {...props} />
              </div>
            </TabPane>
            <TabPane tabId="servicePointsGroupsTab">
              <div className="form-height scrollable">
                <ServicePointsGroupsTab {...props} />
              </div>
            </TabPane>
            <hr />
            {spinner(CREATE + UPDATE) > -1 ? (
              <div className="text-center">
                <div className="spinner">
                  <LoadingIcon />
                </div>
              </div>
            ) : (
              <Protect
                itemType={SCREEN_ELEMENT_TYPES.BUTTON}
                itemName="btn_submit"
              >
                <Button
                  type="submit"
                  color="success"
                  form="workingScheduleForm"
                  className="submit-button"
                  disabled={props.model.disabled}
                  onClick={() => addInvalidationClass(selectedOrganization)}
                >
                  {props.model.id ? t("update") : t("submit")}
                </Button>
              </Protect>
            )}
          </TabContent>
        </Col>
      </Row>
    </Container>
  );
};

const mapStateToProps = (state) => ({
  spinnerActions: state.system.spinnerActions,
  organizations: state.organization,
});

// Mapping the component's props to the related actions
const mapDispatchToProps = (dispatch) => ({
  addItem: (data, gridState) =>
    dispatch(workingSchedulesActions.addItem(data, gridState)),
  updateItem: (id, data, gridState) =>
    dispatch(workingSchedulesActions.updateItem(id, data, gridState)),
  getWorkingScheduleDataById: (id) =>
    dispatch(workingSchedulesActions.getWorkingScheduleDataById(id)),
});

// mapping actions via props
export default connect(
  mapStateToProps,
  mapDispatchToProps
)(WorkingSchedulesForm);
